using System.Threading.Tasks;

namespace IAM.Application.Common.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string body);
    }
}

