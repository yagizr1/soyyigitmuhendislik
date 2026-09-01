using Microsoft.Extensions.Configuration;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Helpers
{
    public static class MailHelper
    {
        private readonly static IConfigurationRoot configuration;
        private readonly static IConfiguration mailInfos;
        private readonly static string mailAdress;
        private readonly static string password;

        static MailHelper()
        {
            configuration = GetMailConfiguration();
            mailInfos = configuration.GetSection("MailInfos");
            mailAdress = mailInfos.GetSection("MailAddress").Value;
            password = mailInfos.GetSection("Password").Value;
        }

        public static void SendMail(IMailLogService mailLogService, string subject, string body, List<string> toList)
        {
            Send(subject, body, toList);
            AddMailLog(mailLogService, subject, body, mailAdress, toList);
        }

        public static void SendMail(string subject, string body, List<string> toList)
        {
            Send(subject, body, toList);
        }

        private static void Send(string subject, string body, List<string> toList)
        {
            try
            {
                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(mailAdress, subject);
                foreach (string to in toList)
                {
                    mailMessage.To.Add(to);
                }
                //mail.Bcc.Add("gizlialici@digersiteadi.com");
                mailMessage.Subject = subject;
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = body;

                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;
                smtpClient.Host = "smtp.yandex.com";
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(mailAdress, password);
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {

            }
        }

        private static IConfigurationRoot GetMailConfiguration()
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                         .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                         .AddJsonFile("appsettings.json")
                         .Build();

            return configuration;
        }

        private static void AddMailLog(IMailLogService mailLogService, string subject, string body, string from, List<string> toList)
        {
            foreach (string to in toList)
            {
                MailLog mailLog = new MailLog
                {
                    Subject = subject,
                    Body = body,
                    From = from,
                    To = to
                };

                mailLogService.Add(mailLog);
            }
        }
    }
}
