using Microsoft.AspNetCore.Mvc;
using DemoApplication.Models;
using DemoApplication.Data;
using DemoApplication.Data.Entities;
using DemoApplication.Services;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using BCrypt.Net;

namespace DemoApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly DemoApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(DemoApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.IsActive);

                if (user == null)
                {
                    ModelState.AddModelError("", "Invalid email or password");
                    return View(model);
                }

                if (model.LoginWithOTP)
                {
                    // OTP login logic
                    if (!string.IsNullOrEmpty(model.OTP))
                    {
                        // Validate OTP
                        if (user.OTP == model.OTP && user.OTPExpiry > DateTime.UtcNow)
                        {
                            // Clear OTP after successful login
                            user.OTP = null;
                            user.OTPExpiry = null;
                            user.OTPAttempts = null;
                            user.LastLoginAt = DateTime.UtcNow;
                            await _context.SaveChangesAsync();

                            // Set session
                            HttpContext.Session.SetInt32("UserId", user.Id);

                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            user.OTPAttempts = (user.OTPAttempts ?? 0) + 1;
                            await _context.SaveChangesAsync();
                            ModelState.AddModelError("", "Invalid or expired OTP");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Please enter OTP");
                    }
                }
                else
                {
                    // Regular password login logic
                    if (BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                    {
                        user.LastLoginAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        // Set session
                        HttpContext.Session.SetInt32("UserId", user.Id);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid email or password");
                    }
                }
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email already registered");
                    return View(model);
                }

                // Create new user
                var user = new User
                {
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    PhoneNumber = model.PhoneNumber,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            return View(model);
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                
                if (user != null)
                {
                    // Generate password reset token
                    var resetToken = Guid.NewGuid().ToString();
                    user.PasswordResetToken = resetToken;
                    user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);
                    await _context.SaveChangesAsync();

                    // Send password reset email
                    var resetLink = Url.Action("ResetPassword", "Account", new { token = resetToken }, Request.Scheme) ?? "";
                    await _emailService.SendPasswordResetAsync(user.Email, resetLink);
                }

                // Don't reveal if email exists or not
                TempData["Message"] = "Password reset link has been sent to your email if the account exists";
                return RedirectToAction("Login");
            }
            return View(model);
        }

        public async Task<IActionResult> SendOTP(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Please enter your email address";
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

            if (user != null)
            {
                // Generate 6-digit OTP
                var otp = new Random().Next(100000, 999999).ToString();
                user.OTP = otp;
                user.OTPExpiry = DateTime.UtcNow.AddMinutes(10);
                user.OTPAttempts = 0;
                await _context.SaveChangesAsync();

                // Send OTP email
                await _emailService.SendOTPAsync(user.Email, otp);
            }

            // Don't reveal if email exists or not
            TempData["Message"] = "OTP has been sent to your email if the account exists";
            return RedirectToAction("Login");
        }

        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel { Token = token };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(
                    u => u.PasswordResetToken == model.Token && 
                         u.PasswordResetTokenExpiry > DateTime.UtcNow);

                if (user != null)
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                    user.PasswordResetToken = null;
                    user.PasswordResetTokenExpiry = null;
                    user.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    TempData["Message"] = "Password reset successful! Please login with your new password.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid or expired reset token");
                }
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

    public class ResetPasswordViewModel
    {
        public string Token { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
