using APIGroove.Interfaces.SMS;
using System.Net.Mail;
using System.Net;

namespace APIGroove.Service.SMS_service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            var fromEmail = _config["Email:From"];
            var password = _config["Email:Password"];

            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(fromEmail, password)
            };

            var mailMessage = new MailMessage(fromEmail, toEmail, subject, body);
            await client.SendMailAsync(mailMessage);

            return true;
        }
    }

}
