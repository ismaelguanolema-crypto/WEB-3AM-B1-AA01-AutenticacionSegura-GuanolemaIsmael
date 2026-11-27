using System.Net;
using System.Net.Mail;
namespace AutoShield.Services;
public interface IEmailService { Task SendAsync(string to, string subject, string body); }
public class SmtpEmailService(IConfiguration config) : IEmailService {
    public async Task SendAsync(string to, string subject, string body) {
        var user = config["Smtp:User"];
        var password = config["Smtp:Password"];
        var from = config["Smtp:From"];
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("SMTP no configurado.");
        using var client = new SmtpClient(config["Smtp:Host"], config.GetValue<int>("Smtp:Port")) {
            EnableSsl=true, UseDefaultCredentials=false, Credentials=new NetworkCredential(user,password)
        };
        using var message = new MailMessage(from,to,subject,body);
        await client.SendMailAsync(message);
    }
}
