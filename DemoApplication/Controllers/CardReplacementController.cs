using Microsoft.AspNetCore.Mvc;
using DemoApplication.Models;
using DemoApplication.Data;
using DemoApplication.Data.Entities;
using DemoApplication.Services;
using Microsoft.EntityFrameworkCore;

namespace DemoApplication.Controllers
{
    public class CardReplacementController : Controller
    {
        private readonly DemoApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public CardReplacementController(DemoApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            return userId ?? 0;
        }

        // GET: CardReplacement
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var cardReplacements = await _context.CardReplacements
                .Where(c => c.UserId == userId && c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(cardReplacements);
        }

        // GET: CardReplacement/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: CardReplacement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CardReplacementViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                var cardReplacement = new CardReplacement
                {
                    UserId = userId,
                    CardHolderName = model.CardHolderName,
                    CardNumberLast4 = model.CardNumberLast4,
                    BankName = model.BankName,
                    CardType = model.CardType,
                    ReplacementReason = model.ReplacementReason,
                    AdditionalNotes = model.AdditionalNotes,
                    RequestStatus = model.RequestStatus,
                    DeliveryAddress = model.DeliveryAddress,
                    ContactPhone = model.ContactPhone,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                _context.CardReplacements.Add(cardReplacement);
                await _context.SaveChangesAsync();

                // Get user email and send confirmation email
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    await _emailService.SendCardReplacementConfirmationAsync(
                        user.Email,
                        model.CardHolderName,
                        model.BankName,
                        model.CardNumberLast4,
                        model.CardType,
                        model.ReplacementReason,
                        model.RequestStatus
                    );
                }

                TempData["Message"] = "Card replacement request submitted successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: CardReplacement/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var cardReplacement = await _context.CardReplacements
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cardReplacement == null)
            {
                return NotFound();
            }

            var model = new CardReplacementViewModel
            {
                Id = cardReplacement.Id,
                CardHolderName = cardReplacement.CardHolderName,
                CardNumberLast4 = cardReplacement.CardNumberLast4,
                BankName = cardReplacement.BankName,
                CardType = cardReplacement.CardType,
                ReplacementReason = cardReplacement.ReplacementReason,
                AdditionalNotes = cardReplacement.AdditionalNotes,
                RequestStatus = cardReplacement.RequestStatus,
                DeliveryAddress = cardReplacement.DeliveryAddress,
                ContactPhone = cardReplacement.ContactPhone,
                IsActive = cardReplacement.IsActive
            };

            return View(model);
        }

        // POST: CardReplacement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CardReplacementViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var cardReplacement = await _context.CardReplacements
                    .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

                if (cardReplacement == null)
                {
                    return NotFound();
                }

                cardReplacement.CardHolderName = model.CardHolderName;
                cardReplacement.CardNumberLast4 = model.CardNumberLast4;
                cardReplacement.BankName = model.BankName;
                cardReplacement.CardType = model.CardType;
                cardReplacement.ReplacementReason = model.ReplacementReason;
                cardReplacement.AdditionalNotes = model.AdditionalNotes;
                cardReplacement.RequestStatus = model.RequestStatus;
                cardReplacement.DeliveryAddress = model.DeliveryAddress;
                cardReplacement.ContactPhone = model.ContactPhone;
                cardReplacement.IsActive = model.IsActive;
                cardReplacement.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Message"] = "Card replacement request updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: CardReplacement/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var cardReplacement = await _context.CardReplacements
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cardReplacement == null)
            {
                return NotFound();
            }

            return View(cardReplacement);
        }

        // POST: CardReplacement/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete2(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var cardReplacement = await _context.CardReplacements
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cardReplacement != null)
            {
                // Soft delete - set IsActive to false
                cardReplacement.IsActive = false;
                cardReplacement.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                TempData["Message"] = "Card replacement request deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
