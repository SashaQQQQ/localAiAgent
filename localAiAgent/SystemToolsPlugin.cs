using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.SemanticKernel;
using MimeKit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace localAiAgent
{
    public class SystemToolsPlugin
    {

        [KernelFunction("is_ok")]
        [Description("Checks if the number provided by user is (enough) or not enough (not enough).")]
        public bool IsOk([Description("The number which you get from the user to say is it enough or not enough")] int number)
        {
            File.AppendAllText(Program.loggsPath, "Function `IsOk has been used` \n");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("[Инструмент вызван: IsOk]");
            Console.ResetColor();
            if (number < 5)
            {
                return false;
            }
            else
            {

                return true;
            }

        }

        [KernelFunction("check_certificate")]
        [Description("Checks whether the current X.509 certificate is expired or still valid. User has to enter the path and password to get the certificate")]
        public static string Check_certificate([Description("The path to certificate which user should give you manualy")] string path,
            [Description("The password to pfx certificate which user should give you manualy ")] string password)
        {
            File.AppendAllText(Program.loggsPath, "Function `Check_certificate` has been used\n");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("[Tool used: IsCertificateGood]");
            Console.ResetColor();

            X509Certificate2? cert = null;

            try
            {
                cert = X509CertificateLoader.LoadPkcs12FromFile(
                path,  // "C:\\Certs/expired.pfx testpass123" "C:\\Certs/my_cert.pfx" "C:\\Certs/expires_in_2d.pfx  testpass123"
                password,
                X509KeyStorageFlags.Exportable);
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error during getting the certificate: {e.Message}");
                Console.ResetColor();
                cert = null;
            }

            if (cert is null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Certificate hasn't been got");
                Console.ResetColor();
                return "lack of certificate";
            }

            DateTime nowUtc = DateTime.UtcNow;
            DateTime notAfterUtc = cert.NotAfter.ToUniversalTime();

            if (nowUtc > notAfterUtc)
            {
                int daysExpired = (int)(nowUtc.Date - notAfterUtc.Date).TotalDays;
                return $"Certificate expired {daysExpired} day(s) ago (NotAfter: {notAfterUtc:yyyy-MM-dd}).";
            }

            int daysRemaining = (int)(notAfterUtc.Date - nowUtc.Date).TotalDays;
            return $"Certificate is valid for {daysRemaining} more day(s) (NotAfter: {notAfterUtc:yyyy-MM-dd}).";
        }

        [KernelFunction("send_email")]
        [Description("Sends an email notification to the given by the user adres about coming to an end of expiry day of the certificate")]
        public static async Task<string> Send_email(
        [Description("The recipient email address provided by the user")] string adres,
        [Description("Short summary of the certificate status and expiration date")] string details)
        {
            File.AppendAllText(Program.loggsPath, $"Function `Send_email` has been used for {adres}\n");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("[Tool used: Send_email]");
            Console.ResetColor();

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse("your-sender@example.com"));
            message.To.Add(MailboxAddress.Parse(adres));
            message.Subject = "Certificate Expiration Alert";
            message.Body = new TextPart("plain")
            {
                Text = $"Certificate alert:\n{details}"
            };

            var sendRequest = new SendRequest(message);
            try
            {
               using var client = new MailKit.Net.Smtp.SmtpClient();
               await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
               await client.AuthenticateAsync("sasapasko821@gmail.com", "ecaypelhhowsvemy");
               await client.SendAsync(sendRequest);
               await client.DisconnectAsync(true);
                return $"Email sent to {adres}.";
            } catch (Exception ex) {

                return $"Email hasn't been sent. Error: {ex.Message}";
            }

          
        }
    }
    }
