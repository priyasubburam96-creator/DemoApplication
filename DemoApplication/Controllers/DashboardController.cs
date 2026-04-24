using Microsoft.AspNetCore.Mvc;
using DemoApplication.Data;
using DemoApplication.Data.Entities;
using Microsoft.EntityFrameworkCore;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace DemoApplication.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DemoApplicationDbContext _context;

        public DashboardController(DemoApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            return userId ?? 0;
        }

        // GET: Dashboard
        public IActionResult Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // GET: Dashboard/GetCardReplacements (for DataTable server-side processing)
        [HttpGet]
        public async Task<IActionResult> GetCardReplacements()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var draw = Request.Query["draw"].FirstOrDefault();
            var start = Request.Query["start"].FirstOrDefault();
            var length = Request.Query["length"].FirstOrDefault();
            var sortColumn = Request.Query["columns[" + Request.Query["order[0][column]"].FirstOrDefault() + "][data]"].FirstOrDefault();
            var sortColumnDirection = Request.Query["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Query["search[value]"].FirstOrDefault();
            var usernameFilter = Request.Query["usernameFilter"].FirstOrDefault();
            var fromDateFilter = Request.Query["fromDateFilter"].FirstOrDefault();
            var toDateFilter = Request.Query["toDateFilter"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var cardReplacementsQuery = _context.CardReplacements.Where(c => c.UserId == userId);

            // Custom card holder/bank filter
            if (!string.IsNullOrEmpty(usernameFilter))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m =>
                    m.CardHolderName.Contains(usernameFilter) ||
                    m.BankName.Contains(usernameFilter) ||
                    m.CardType.Contains(usernameFilter));
            }

            // Date range filter
            if (!string.IsNullOrEmpty(fromDateFilter) && DateTime.TryParse(fromDateFilter, out DateTime fromDate))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt >= fromDate);
            }

            if (!string.IsNullOrEmpty(toDateFilter) && DateTime.TryParse(toDateFilter, out DateTime toDate))
            {
                // Set toDate to end of day
                toDate = toDate.AddDays(1).AddTicks(-1);
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt <= toDate);
            }

            // DataTable search (global search)
            if (!string.IsNullOrEmpty(searchValue))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m =>
                    m.CardHolderName.Contains(searchValue) ||
                    m.BankName.Contains(searchValue) ||
                    m.CardType.Contains(searchValue) ||
                    m.ReplacementReason.Contains(searchValue) ||
                    m.RequestStatus.Contains(searchValue));
            }

            // Sorting
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection))
            {
                switch (sortColumn)
                {
                    case "cardHolderName":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.CardHolderName) : cardReplacementsQuery.OrderByDescending(c => c.CardHolderName);
                        break;
                    case "bankName":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.BankName) : cardReplacementsQuery.OrderByDescending(c => c.BankName);
                        break;
                    case "cardType":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.CardType) : cardReplacementsQuery.OrderByDescending(c => c.CardType);
                        break;
                    case "replacementReason":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.ReplacementReason) : cardReplacementsQuery.OrderByDescending(c => c.ReplacementReason);
                        break;
                    case "requestStatus":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.RequestStatus) : cardReplacementsQuery.OrderByDescending(c => c.RequestStatus);
                        break;
                    case "createdAt":
                        cardReplacementsQuery = sortColumnDirection == "asc" ? cardReplacementsQuery.OrderBy(c => c.CreatedAt) : cardReplacementsQuery.OrderByDescending(c => c.CreatedAt);
                        break;
                    default:
                        cardReplacementsQuery = cardReplacementsQuery.OrderByDescending(c => c.CreatedAt);
                        break;
                }
            }
            else
            {
                cardReplacementsQuery = cardReplacementsQuery.OrderByDescending(c => c.CreatedAt);
            }

            recordsTotal = await cardReplacementsQuery.CountAsync();

            var data = await cardReplacementsQuery.Skip(skip).Take(pageSize).ToListAsync();

            return Json(new
            {
                draw = draw,
                recordsFiltered = recordsTotal,
                recordsTotal = recordsTotal,
                data = data
            });
        }

        // GET: Dashboard/ExportPDF
        [HttpGet]
        public async Task<IActionResult> ExportPDF(string? usernameFilter, string? fromDateFilter, string? toDateFilter)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            IQueryable<CardReplacement> cardReplacementsQuery = _context.CardReplacements
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt);

            if (!string.IsNullOrEmpty(usernameFilter))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m =>
                    m.CardHolderName.Contains(usernameFilter) ||
                    m.BankName.Contains(usernameFilter) ||
                    m.CardType.Contains(usernameFilter));
            }

            if (!string.IsNullOrEmpty(fromDateFilter) && DateTime.TryParse(fromDateFilter, out DateTime fromDate))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt >= fromDate);
            }

            if (!string.IsNullOrEmpty(toDateFilter) && DateTime.TryParse(toDateFilter, out DateTime toDate))
            {
                toDate = toDate.AddDays(1).AddTicks(-1);
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt <= toDate);
            }

            var cardReplacements = await cardReplacementsQuery.ToListAsync();

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4, 10, 10, 10, 10);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Title
                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.DARK_GRAY);
                Paragraph title = new Paragraph("Card Replacement Requests Report", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);
                document.Add(new Paragraph(" "));

                // Table
                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;

                // Headers
                Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE);
                BaseColor headerColor = new BaseColor(102, 126, 234);

                AddCell(table, "ID", headerFont, headerColor);
                AddCell(table, "Card Holder", headerFont, headerColor);
                AddCell(table, "Bank", headerFont, headerColor);
                AddCell(table, "Card Type", headerFont, headerColor);
                AddCell(table, "Reason", headerFont, headerColor);
                AddCell(table, "Status", headerFont, headerColor);

                // Data
                Font dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.DARK_GRAY);

                foreach (var cardReplacement in cardReplacements)
                {
                    AddCell(table, cardReplacement.Id.ToString(), dataFont, BaseColor.WHITE);
                    AddCell(table, cardReplacement.CardHolderName, dataFont, BaseColor.WHITE);
                    AddCell(table, cardReplacement.BankName, dataFont, BaseColor.WHITE);
                    AddCell(table, cardReplacement.CardType, dataFont, BaseColor.WHITE);
                    AddCell(table, cardReplacement.ReplacementReason, dataFont, BaseColor.WHITE);
                    AddCell(table, cardReplacement.RequestStatus, dataFont, BaseColor.WHITE);
                }

                document.Add(table);
                document.Close();

                return File(stream.ToArray(), "application/pdf", "CardReplacementsReport.pdf");
            }
        }

        // GET: Dashboard/ExportExcel
        [HttpGet]
        public async Task<IActionResult> ExportExcel(string? usernameFilter, string? fromDateFilter, string? toDateFilter)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            IQueryable<CardReplacement> cardReplacementsQuery = _context.CardReplacements
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt);

            if (!string.IsNullOrEmpty(usernameFilter))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m =>
                    m.CardHolderName.Contains(usernameFilter) ||
                    m.BankName.Contains(usernameFilter) ||
                    m.CardType.Contains(usernameFilter));
            }

            if (!string.IsNullOrEmpty(fromDateFilter) && DateTime.TryParse(fromDateFilter, out DateTime fromDate))
            {
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt >= fromDate);
            }

            if (!string.IsNullOrEmpty(toDateFilter) && DateTime.TryParse(toDateFilter, out DateTime toDate))
            {
                toDate = toDate.AddDays(1).AddTicks(-1);
                cardReplacementsQuery = cardReplacementsQuery.Where(m => m.CreatedAt <= toDate);
            }

            var cardReplacements = await cardReplacementsQuery.ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("CardReplacements");

                // Headers
                worksheet.Cell("A1").Value = "ID";
                worksheet.Cell("B1").Value = "Card Holder Name";
                worksheet.Cell("C1").Value = "Bank Name";
                worksheet.Cell("D1").Value = "Card Number (Last 4)";
                worksheet.Cell("E1").Value = "Card Type";
                worksheet.Cell("F1").Value = "Replacement Reason";
                worksheet.Cell("G1").Value = "Request Status";
                worksheet.Cell("H1").Value = "Contact Phone";
                worksheet.Cell("I1").Value = "Created At";

                // Style headers
                var headerRange = worksheet.Range("A1:I1");
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#667eea");
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Font.Bold = true;

                // Data
                int row = 2;
                foreach (var cardReplacement in cardReplacements)
                {
                    worksheet.Cell(row, 1).Value = cardReplacement.Id;
                    worksheet.Cell(row, 2).Value = cardReplacement.CardHolderName;
                    worksheet.Cell(row, 3).Value = cardReplacement.BankName;
                    worksheet.Cell(row, 4).Value = "**** " + cardReplacement.CardNumberLast4;
                    worksheet.Cell(row, 5).Value = cardReplacement.CardType;
                    worksheet.Cell(row, 6).Value = cardReplacement.ReplacementReason;
                    worksheet.Cell(row, 7).Value = cardReplacement.RequestStatus;
                    worksheet.Cell(row, 8).Value = cardReplacement.ContactPhone;
                    worksheet.Cell(row, 9).Value = cardReplacement.CreatedAt.ToString("yyyy-MM-dd HH:mm");

                    // Style status
                    switch (cardReplacement.RequestStatus.ToLower())
                    {
                        case "pending":
                            worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml("#fff3cd");
                            break;
                        case "approved":
                            worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml("#d4edda");
                            break;
                        case "rejected":
                            worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8d7da");
                            break;
                        case "completed":
                            worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml("#cce5ff");
                            break;
                    }

                    row++;
                }

                // Auto-fit columns
                worksheet.Columns().AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CardReplacementsReport.xlsx");
                }
            }
        }

        private void AddCell(PdfPTable table, string text, Font font, BaseColor backgroundColor)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = backgroundColor;
            cell.Padding = 8;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
        }
    }
}
