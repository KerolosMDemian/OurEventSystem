namespace OurEventSystem.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string htmlBody, byte[] qrImage);
    }
}
