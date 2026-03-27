using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IEmailService
    {
        Task<bool> SendSmtpEmailAsync(string toEmail, string subject, string body, CancellationToken ct);
    }
}
