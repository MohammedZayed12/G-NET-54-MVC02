using System.Net;
using System.Net.Mail;

namespace GymManagement.Services;

public sealed class SmtpEmailSender : IAppEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(string recipient, string subject, string body)
    {
        var host = _configuration["Email:Smtp:Host"];
        var fromAddress = _configuration["Email:Smtp:From"];
        var username = _configuration["Email:Smtp:Username"];
        var password = _configuration["Email:Smtp:Password"];
        var port = _configuration.GetValue<int?>("Email:Smtp:Port") ?? 587;
        var enableSsl = _configuration.GetValue<bool?>("Email:Smtp:EnableSsl") ?? true;

        if (string.IsNullOrWhiteSpace(host)
            || string.IsNullOrWhiteSpace(fromAddress)
            || string.IsNullOrWhiteSpace(username)
            || string.IsNullOrWhiteSpace(password)
            || !enableSsl)
        {
            throw new InvalidOperationException("SMTP email settings are incomplete or do not require TLS.");
        }

        using var message = new MailMessage(fromAddress, recipient, subject, body)
        {
            IsBodyHtml = false
        };
        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(username, password),
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        await client.SendMailAsync(message);
    }
}
