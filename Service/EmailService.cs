using System.Net;
using System.Net.Mail;

namespace Velmora.Service
{

    public interface IEmailService
    {
        Task SendOtpEmailAsync(string toEmail, string otp);
    }
    public class EmailService : IEmailService
    {
        public async Task SendOtpEmailAsync(string toEmail, string otp)
        {
            var message = new MailMessage();

            message.From = new MailAddress("velmora491@gmail.com");

            message.To.Add(toEmail);

            message.Subject = "Your OTP Code";

            message.Body = $"Your OTP code is: {otp}";

            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("velmora491@gmail.com", "ehsb fbva ooja tcgh\r\n"),
                EnableSsl = true,
            };
            await smtp.SendMailAsync(message);
        }
    }
}
