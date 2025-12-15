using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace UniSphereLMS
{
    public static class EmailSender
    {
        /// <summary>
        /// Sends an OTP email asynchronously using MailKit.
        /// SMTP credentials should be stored in App.config:
        /// 
        /// <appSettings>
        ///   <add key="SmtpHost" value="smtp.gmail.com" />
        ///   <add key="SmtpPort" value="587" />
        ///   <add key="SmtpUser" value="your_email@gmail.com" />
        ///   <add key="SmtpPass" value="your_app_password" />
        ///   <add key="SmtpSecurity" value="StartTls" />
        /// </appSettings>
        /// </summary>
        public static async Task SendOTPAsync(string toEmail, string otp)
        {
            string smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
            int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
            string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
            string smtpPass = ConfigurationManager.AppSettings["SmtpPass"];
            string smtpSecurity = ConfigurationManager.AppSettings["SmtpSecurity"] ?? "StartTls";

            // Determine the security option manually (compatible with C# 7.3)
            SecureSocketOptions securityOption;
            string sec = smtpSecurity.Trim().ToLower();

            if (sec == "none")
                securityOption = SecureSocketOptions.None;
            else if (sec == "ssl")
                securityOption = SecureSocketOptions.SslOnConnect;
            else if (sec == "autostarttls")
                securityOption = SecureSocketOptions.StartTlsWhenAvailable;
            else
                securityOption = SecureSocketOptions.StartTls;

            // Build the email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("UniSphere LMS", smtpUser));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Your UniSphere OTP Code";

            message.Body = new TextPart("plain")
            {
                Text = "Your OTP code is: " + otp + "\nIt will expire in 10 minutes."
            };

            try
            {
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(smtpHost, smtpPort, securityOption);
                    await client.AuthenticateAsync(smtpUser, smtpPass);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to send OTP email: " + ex.Message);
            }
        }

        // Synchronous fallback for legacy calls
        public static void SendOTP(string toEmail, string otp)
        {
            try
            {
                SendOTPAsync(toEmail, otp).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to send OTP email: " + ex.Message);
            }
        }
    }
}
