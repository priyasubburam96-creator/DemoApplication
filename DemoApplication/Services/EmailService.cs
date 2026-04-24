using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;

namespace DemoApplication.Services
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = "";
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; } = "";
        public string SmtpPassword { get; set; } = "";
        public string FromEmail { get; set; } = "";
        public string FromName { get; set; } = "";
    }

    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendOTPAsync(string toEmail, string otp);
        Task SendPasswordResetAsync(string toEmail, string resetLink);
        Task SendBankAccountConfirmationAsync(string toEmail, string accountName, string bankName, string accountNumber, string accountType, string balance, string currency);
        Task SendCardReplacementConfirmationAsync(string toEmail, string cardHolderName, string bankName, string cardNumberLast4, string cardType, string replacementReason, string requestStatus);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = body
            };

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
        }

        public async Task SendOTPAsync(string toEmail, string otp)
        {
            var subject = "Your OTP Code";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Your OTP Code</h2>
                    <p>Use the following One-Time Password (OTP) to complete your login:</p>
                    <h1 style='color: #667eea; font-size: 32px; letter-spacing: 5px;'>{otp}</h1>
                    <p>This OTP will expire in 10 minutes.</p>
                    <p>If you didn't request this OTP, please ignore this email.</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetAsync(string toEmail, string resetLink)
        {
            var subject = "Password Reset Request";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Password Reset Request</h2>
                    <p>You requested a password reset for your account.</p>
                    <p>Click the link below to reset your password:</p>
                    <p><a href='{resetLink}' style='color: #667eea; font-weight: bold;'>Reset Password</a></p>
                    <p>This link will expire in 30 minutes.</p>
                    <p>If you didn't request this password reset, please ignore this email.</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendBankAccountConfirmationAsync(string toEmail, string accountName, string bankName, string accountNumber, string accountType, string balance, string currency)
        {
            var subject = "Bank Account Added Successfully";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2 style='color: #667eea;'>Bank Account Added Successfully</h2>
                    <p>Your bank account has been successfully added to your profile.</p>
                    
                    <div style='background: #f8f9ff; padding: 20px; border-radius: 10px; margin: 20px 0;'>
                        <h3 style='color: #333; margin-top: 0;'>Account Details:</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Account Name:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{accountName}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Bank Name:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{bankName}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Account Number:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>**** **** **** {accountNumber.Substring(Math.Max(0, accountNumber.Length - 4))}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Account Type:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{accountType}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px;'><strong>Balance:</strong></td>
                                <td style='padding: 10px;'>{balance} {currency}</td>
                            </tr>
                        </table>
                    </div>
                    
                    <p>You can view all your bank accounts by logging into your account.</p>
                    <p>If you didn't add this account, please contact support immediately.</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendCardReplacementConfirmationAsync(string toEmail, string cardHolderName, string bankName, string cardNumberLast4, string cardType, string replacementReason, string requestStatus)
        {
            var subject = "Card Replacement Request Submitted";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2 style='color: #667eea;'>Card Replacement Request Submitted</h2>
                    <p>Your card replacement request has been successfully submitted and is being processed.</p>
                    
                    <div style='background: #f8f9ff; padding: 20px; border-radius: 10px; margin: 20px 0;'>
                        <h3 style='color: #333; margin-top: 0;'>Request Details:</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Card Holder Name:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{cardHolderName}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Bank Name:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{bankName}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Card Number (Last 4):</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>**** {cardNumberLast4}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Card Type:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{cardType}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'><strong>Replacement Reason:</strong></td>
                                <td style='padding: 10px; border-bottom: 1px solid #e1e1e1;'>{replacementReason}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px;'><strong>Request Status:</strong></td>
                                <td style='padding: 10px;'><span style='background: #667eea; color: white; padding: 5px 10px; border-radius: 15px; font-size: 12px;'>{requestStatus}</span></td>
                            </tr>
                        </table>
                    </div>
                    
                    <p>We will process your request and notify you once your new card is ready for delivery.</p>
                    <p>If you didn't submit this request, please contact support immediately.</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}
