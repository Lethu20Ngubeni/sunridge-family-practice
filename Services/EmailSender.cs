
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Sunridge_Family_Practice.ViewModels;

namespace Sunridge_Family_Practice.Services;

public class EmailSender(
    IConfiguration config,
    ILogger<EmailSender> logger)
{
    public async Task<bool> SendEnquiryAsync(ContactViewModel enquiry)
    {
        try
        {
            var fromEmail = config["Email:From"];
            var ownerEmail = config["Email:OwnerAddress"];
            var host = config["Email:Host"];
            var username = config["Email:User"];
            var password = config["Email:Password"];
            var port = config.GetValue<int>("Email:Port", 587);

            if (string.IsNullOrWhiteSpace(fromEmail) ||
                string.IsNullOrWhiteSpace(ownerEmail) ||
                string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Email configuration is incomplete.");
                return false;
            }

            var mail = new MimeMessage();

            mail.From.Add(new MailboxAddress("Sunridge website", fromEmail));
            mail.To.Add(MailboxAddress.Parse(ownerEmail));

            // Replies will go directly to the visitor.
            mail.ReplyTo.Add(MailboxAddress.Parse(enquiry.Email));

            mail.Subject = $"Website message: {enquiry.Reason}";

            mail.Body = new TextPart("plain")
            {
                Text = $"""
                    Name: {enquiry.Name}
                    Email: {enquiry.Email}
                    Phone: {enquiry.Phone}

                    Message:
                    {enquiry.Message}
                    """
            };

            using var client = new MailKit.Net.Smtp.SmtpClient
            {
                Timeout = 10000
            };

            await client.ConnectAsync(
                host,
                port,
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(username, password);

            await client.SendAsync(mail);

            await client.DisconnectAsync(true);

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Contact email could not be sent.");
            return false;
        }
    }
}
