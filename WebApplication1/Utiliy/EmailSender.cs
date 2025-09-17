namespace SpreeXp.API.Utiliy
{
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Mail;
    using System.Threading.Tasks;
    using EmailSettings = SpreeXp.API.Models.ServiceModel.EmailSettings;
    public interface IEmailSender
    {
        Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            IEnumerable<string> ccEmails = null,
            IEnumerable<Attachment> attachments = null);
    }
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings emailSettings;

        public EmailSender(IOptions<EmailSettings> emailSettings)
        {
            this.emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            IEnumerable<string> ccEmails = null,
            IEnumerable<Attachment> attachments = null)
        {
            var smtpClient = new SmtpClient(emailSettings.SmtpServer)
            {
                Port = emailSettings.SmtpPort,
                Credentials = new NetworkCredential(emailSettings.SmtpUsername, emailSettings.SmtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailSettings.FromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            // Add CC addresses if provided
            if (ccEmails != null)
            {
                foreach (var ccEmail in ccEmails)
                {
                    mailMessage.CC.Add(ccEmail);
                }
            }

            // Add attachments if provided
            if (attachments != null)
            {
                foreach (var attachment in attachments)
                {
                    mailMessage.Attachments.Add(attachment);
                }
            }

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
                Console.WriteLine("Email sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
            }
            finally
            {
                foreach (var attachment in mailMessage.Attachments)
                {
                    attachment.Dispose();
                }
            }
        }
    }
}
