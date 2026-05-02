using System;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Readora Official", "appreadora@gmail.com"));
                message.To.Add(new MailboxAddress("Test", "appreadora@gmail.com")); // send to itself
                message.Subject = "Test Email from Readora";

                var bodyBuilder = new BodyBuilder { HtmlBody = "<h1>Test Email</h1><p>If you see this, email is working.</p>" };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                
                Console.WriteLine("Connecting to SMTP server...");
                client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                
                Console.WriteLine("Authenticating...");
                client.Authenticate("appreadora@gmail.com", "mfyrjsogsvjknbhc");
                
                Console.WriteLine("Sending message...");
                client.Send(message);
                
                Console.WriteLine("Disconnecting...");
                client.Disconnect(true);

                Console.WriteLine("SUCCESS: Email sent perfectly!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR DETAILS:");
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
