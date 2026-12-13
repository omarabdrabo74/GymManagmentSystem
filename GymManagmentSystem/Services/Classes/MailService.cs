using GymManagmentSystem.MailHelpers;
using GymManagmentSystem.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagmentSystem.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _options;

        public MailService(IOptions<MailSettings> options)
        {
            _options = options.Value;
        }
        public async Task SendEmailAsync(Email email)
        {
            //option pattern

            //send email
            //mail server=google
            //protocol=smtp
            var mail = new MimeMessage() { Subject = email.Subject };


            mail.From.Add(new MailboxAddress(_options.DisplayName, _options.Email));
                mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };
            using var smtp =new  SmtpClient();
         await   smtp.ConnectAsync(_options.Host,_options.Port, SecureSocketOptions.StartTls);
         await   smtp.AuthenticateAsync(_options.Email, _options.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
