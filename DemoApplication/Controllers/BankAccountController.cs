using Microsoft.AspNetCore.Mvc;
using DemoApplication.Models;
using DemoApplication.Data;
using DemoApplication.Data.Entities;
using DemoApplication.Services;
using Microsoft.EntityFrameworkCore;

namespace DemoApplication.Controllers
{
    public class BankAccountController : Controller
    {
        private readonly DemoApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public BankAccountController(DemoApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private int GetCurrentUserId()
        {
            // For now, we'll use session to store user ID
            // In production, use proper authentication (ASP.NET Identity, JWT, etc.)
            var userId = HttpContext.Session.GetInt32("UserId");
            return userId ?? 0;
        }

        // GET: BankAccount
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var bankAccounts = await _context.BankAccounts
                .Where(b => b.UserId == userId && b.IsActive)
                .OrderByDescending(b => b.IsPrimary)
                .ThenBy(b => b.CreatedAt)
                .ToListAsync();

            return View(bankAccounts);
        }

        // GET: BankAccount/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: BankAccount/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BankAccountViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                // Check if account number already exists for this user
                var existingAccount = await _context.BankAccounts
                    .FirstOrDefaultAsync(b => b.AccountNumber == model.AccountNumber && b.UserId == userId);

                if (existingAccount != null)
                {
                    ModelState.AddModelError("AccountNumber", "Account number already exists");
                    return View(model);
                }

                // If this is set as primary, remove primary flag from other accounts
                if (model.IsPrimary)
                {
                    var existingPrimary = await _context.BankAccounts
                        .Where(b => b.UserId == userId && b.IsPrimary)
                        .ToListAsync();
                    
                    foreach (var account in existingPrimary)
                    {
                        account.IsPrimary = false;
                    }
                }

                var bankAccount = new BankAccount
                {
                    UserId = userId,
                    AccountName = model.AccountName,
                    AccountNumber = model.AccountNumber,
                    BankName = model.BankName,
                    IFSCCode = model.IFSCCode,
                    BranchName = model.BranchName,
                    AccountType = model.AccountType,
                    Balance = model.Balance,
                    Currency = model.Currency,
                    IsActive = model.IsActive,
                    IsPrimary = model.IsPrimary,
                    CreatedAt = DateTime.UtcNow
                };

                _context.BankAccounts.Add(bankAccount);
                await _context.SaveChangesAsync();

                // Get user email and send confirmation email
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    await _emailService.SendBankAccountConfirmationAsync(
                        user.Email,
                        model.AccountName,
                        model.BankName,
                        model.AccountNumber,
                        model.AccountType,
                        model.Balance.ToString("N2"),
                        model.Currency
                    );
                }

                TempData["Message"] = "Bank account added successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: BankAccount/Edit/5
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

            var bankAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (bankAccount == null)
            {
                return NotFound();
            }

            var model = new BankAccountViewModel
            {
                Id = bankAccount.Id,
                AccountName = bankAccount.AccountName,
                AccountNumber = bankAccount.AccountNumber,
                BankName = bankAccount.BankName,
                IFSCCode = bankAccount.IFSCCode,
                BranchName = bankAccount.BranchName,
                AccountType = bankAccount.AccountType,
                Balance = bankAccount.Balance,
                Currency = bankAccount.Currency,
                IsActive = bankAccount.IsActive,
                IsPrimary = bankAccount.IsPrimary
            };

            return View(model);
        }

        // POST: BankAccount/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BankAccountViewModel model)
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
                var bankAccount = await _context.BankAccounts
                    .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

                if (bankAccount == null)
                {
                    return NotFound();
                }

                // Check if account number already exists for another account
                var existingAccount = await _context.BankAccounts
                    .FirstOrDefaultAsync(b => b.AccountNumber == model.AccountNumber && 
                                            b.UserId == userId && 
                                            b.Id != id);

                if (existingAccount != null)
                {
                    ModelState.AddModelError("AccountNumber", "Account number already exists");
                    return View(model);
                }

                // If this is set as primary, remove primary flag from other accounts
                if (model.IsPrimary && !bankAccount.IsPrimary)
                {
                    var existingPrimary = await _context.BankAccounts
                        .Where(b => b.UserId == userId && b.IsPrimary && b.Id != id)
                        .ToListAsync();
                    
                    foreach (var account in existingPrimary)
                    {
                        account.IsPrimary = false;
                    }
                }

                bankAccount.AccountName = model.AccountName;
                bankAccount.AccountNumber = model.AccountNumber;
                bankAccount.BankName = model.BankName;
                bankAccount.IFSCCode = model.IFSCCode;
                bankAccount.BranchName = model.BranchName;
                bankAccount.AccountType = model.AccountType;
                bankAccount.Balance = model.Balance;
                bankAccount.Currency = model.Currency;
                bankAccount.IsActive = model.IsActive;
                bankAccount.IsPrimary = model.IsPrimary;
                bankAccount.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Message"] = "Bank account updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: BankAccount/Delete/5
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

            var bankAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (bankAccount == null)
            {
                return NotFound();
            }

            return View(bankAccount);
        }

        // POST: BankAccount/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete2(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var bankAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (bankAccount != null)
            {
                // Soft delete - set IsActive to false
                bankAccount.IsActive = false;
                bankAccount.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                TempData["Message"] = "Bank account deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: BankAccount/SetPrimary/5
        [HttpPost]
        public async Task<IActionResult> SetPrimary(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var bankAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (bankAccount != null)
            {
                // Remove primary flag from all accounts
                var allAccounts = await _context.BankAccounts
                    .Where(b => b.UserId == userId)
                    .ToListAsync();

                foreach (var account in allAccounts)
                {
                    account.IsPrimary = (account.Id == id);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
