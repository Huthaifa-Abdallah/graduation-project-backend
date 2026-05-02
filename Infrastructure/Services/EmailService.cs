using Application.Abstractions;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendSmtpEmailAsync(string toEmail, string subject, string body, CancellationToken ct)
        {
            try
            {
                var emailSettings = _configuration.GetSection("Email");
                
                var senderName = emailSettings["SenderName"] ?? "System";
                var senderEmail = emailSettings["Username"] ?? throw new InvalidOperationException("Email:Username configuration is missing.");
                
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = body };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                
                // Add a timeout (e.g., 10 seconds) to prevent the request from hanging forever
                client.Timeout = 10000; 
                
                var host = emailSettings["Host"] ?? throw new InvalidOperationException("Email:Host configuration is missing.");
                var username = emailSettings["Username"] ?? throw new InvalidOperationException("Email:Username configuration is missing.");
                var password = emailSettings["Password"] ?? throw new InvalidOperationException("Email:Password configuration is missing.");

                Console.WriteLine($"[EmailService] Attempting to connect to {host}...");

                // For Gmail/Standard SMTP, we usually use StartTls on port 587
                await client.ConnectAsync(
                    host, 
                    int.Parse(emailSettings["Port"] ?? "587"), 
                    SecureSocketOptions.StartTls, 
                    ct);

                Console.WriteLine($"[EmailService] Authenticating as {username}...");
                await client.AuthenticateAsync(username, password, ct);
                
                Console.WriteLine($"[EmailService] Sending email to {toEmail}...");
                await client.SendAsync(message, ct);
                
                await client.DisconnectAsync(true, ct);

                Console.WriteLine($"[EmailService] Email sent successfully to {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                // Crucial for debugging on Render
                Console.WriteLine($"[EmailService] ERROR: Email sending failed to {toEmail}. Reason: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[EmailService] Inner Exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }
    }
}
