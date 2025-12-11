using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;


namespace OurEventSystem.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _cfg;
        public EmailSender(IOptions<EmailSettings> cfg) => _cfg = cfg.Value;

        public async Task SendEmailAsync(string to, string subject, string htmlBody, byte[] qrImage)
        {
            using var msg = new MailMessage();
            msg.From = new MailAddress(_cfg.SenderEmail);
            msg.To.Add(to);
            msg.Subject = subject;
            msg.Body = htmlBody;
            msg.IsBodyHtml = true;

            using var ms = new MemoryStream(qrImage);
            msg.Attachments.Add(new Attachment(ms, "qrcode.png", "image/png"));

            using var client = new SmtpClient(_cfg.SmtpServer, _cfg.Port)
            {
                Credentials = new NetworkCredential(_cfg.SenderEmail, _cfg.SenderPassword),
                EnableSsl = true
            };
            await client.SendMailAsync(msg);
        }
    }
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string SenderEmail { get; set; }
        public string SenderPassword { get; set; }
    }


}
