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
                
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["Username"]));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = body };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                
                // For Gmail/Standard SMTP, we usually use StartTls on port 587
                await client.ConnectAsync(
                    emailSettings["Host"], 
                    int.Parse(emailSettings["Port"] ?? "587"), 
                    SecureSocketOptions.StartTls, 
                    ct);

                await client.AuthenticateAsync(emailSettings["Username"], emailSettings["Password"], ct);
                await client.SendAsync(message, ct);
                await client.DisconnectAsync(true, ct);

                return true;
            }
            catch (Exception ex)
            {
                // In a real app, log the exception here (e.g. using ILogger)
                Console.WriteLine($"Email sending failed: {ex.Message}");
                return false;
            }
        }
    }
}
