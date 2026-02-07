using System;
using System.Net;
using System.Net.Mail;

/// <summary>
/// Summary description for MailService
/// </summary>
public class MailService
{
    public bool SendEmail(string toAddress, string subject, string body)
    {
        try
        {
            // Define email settings
            string fromAddress1 = "netbeans927@gmail.com";
            string displayName = "noreply";
            string username = "netbeans927@gmail.com";
            string password = "rnnlweupujfawbqd";
            string host = "smtp.gmail.com";
            int port = 587;
            bool enableSsl = true;

            // Create the mail message (using System.Net.Mail.MailMessage)
            System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage
            {
                From = new MailAddress(fromAddress1, displayName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true // set to false if body is plain text
            };
            mailMessage.To.Add(toAddress);

            // Set up the SMTP client
            SmtpClient smtpClient = new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl
            };

            // Send the email
            smtpClient.Send(mailMessage);

            return true; // Email sent successfully
        }
        catch (Exception ex)
        {
            // Log the exception (you can log it or handle as needed)
            Console.WriteLine($"Error sending email: {ex.Message}");
            return false; // Error occurred while sending email
        }
    }
}