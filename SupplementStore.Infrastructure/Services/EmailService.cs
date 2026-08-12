using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Options;
using SupplementStore.Application.DTOs.Email;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(
        IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string body)
    {
        var email = new MimeMessage();

        email.From.Add(
            MailboxAddress.Parse(
                _settings.SenderEmail));

        email.To.Add(
            MailboxAddress.Parse(toEmail));

        email.Subject = subject;

        email.Body = new TextPart("html")
        {
            Text = body
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _settings.SmtpServer,
            _settings.Port,
            MailKit.Security.SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _settings.SenderEmail,
            _settings.SenderPassword);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}