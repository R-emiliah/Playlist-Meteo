using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace Playlist_meteo.Services;

public class EmailSender : IEmailSender {
    private readonly IConfiguration _config;

    public EmailSender(IConfiguration config) {
        _config = config;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage) {
        var host = _config["Email:Host"]; // smtp.gmail.com
        var port = int.Parse(_config["Email:Port"] ?? "587");
        var username = _config["Email:Username"];
        var password = _config["Email:Password"];

        using var client = new SmtpClient(host, port);
        client.EnableSsl = true;
        client.Credentials = new NetworkCredential(username, password);

        var message = new MailMessage(username!, email, subject, htmlMessage);
        message.IsBodyHtml = true;

        await client.SendMailAsync(message);
    }
}
