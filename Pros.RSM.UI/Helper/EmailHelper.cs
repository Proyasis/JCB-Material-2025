using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Pros.RSM.Business.Models.ViewModels;
using System.Threading;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using Pros.RSM.UI;
using Pros.RSM.Business.Models.Security;

namespace Pros.RSM.UI
{
    public static class EmailHelper
    {
        static string EmailFrom = AppSettings.EmailFrom;
        static string EmailTo = AppSettings.EmailTo;
        static string EmalSSLEnable = AppSettings.EmalSSLEnable;
        static string EmailPassword = AppSettings.EmailPassword;
        static string EmailPort = AppSettings.EmailPort;
        static string EmailSmtpClient = AppSettings.EmailSmtpClient;

        public static void SendEmail(EmailViewModel model)
        {
            try
            {
                MailMessage mailMsg = new MailMessage();
                mailMsg.Subject = model.EmailSubject;
                mailMsg.Body = model.EmailBody;
                mailMsg.To.Add(new MailAddress(model.EmailTo));
                if (model.EmailCC != null)
                    mailMsg.Bcc.Add(new MailAddress(model.EmailCC));
                mailMsg.From = new MailAddress(EmailFrom);


                mailMsg.IsBodyHtml = true;
                SmtpClient smtpClient = new SmtpClient(EmailSmtpClient);
                NetworkCredential networkCredential = new NetworkCredential();
                networkCredential.UserName = mailMsg.From.ToString();
                var encriptString = CryptographicHelper.Encryptor(EmailPassword, DbConstants.EncryptionKey);
                networkCredential.Password = CryptographicHelper.DecryptFromBase64String(encriptString, DbConstants.EncryptionKey);
                smtpClient.Credentials = networkCredential;
                smtpClient.Port = Convert.ToInt32(EmailPort);

                //If you are using gmail account then
                smtpClient.EnableSsl = Convert.ToBoolean(EmalSSLEnable);

                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtpClient.Send(mailMsg);
                //ActivityLog.CreateActivityLog((Thread.CurrentPrincipal.Identity.IsAuthenticated ? (Thread.CurrentPrincipal as CITSPrintSWPrincipal).UserKey : 0), null, null, DbConstants.LogType.Info,"","");

            }
            catch (SmtpException ex)
            {
                //ActivityLog.CreateActivityLog((Thread.CurrentPrincipal.Identity.IsAuthenticated ? (Thread.CurrentPrincipal as CITSPrintSWPrincipal).UserKey : 0), null, null, DbConstants.LogType.Error, "", ex.GetBaseException().Message);
                // Code to Log error
            }
        }


        public static void SendMailWithAttachment(EmailViewModel model)
        {


            //WebMail.SmtpServer = "smtp.gmail.com";
            ////gmail port to send emails  
            //WebMail.SmtpPort = 587;
            //WebMail.SmtpUseDefaultCredentials = true;
            ////sending emails with secure protocol  
            //WebMail.EnableSsl = true;
            ////EmailId used to send emails from application  
            //WebMail.UserName = "edusuitemail@gmail.com";
            //var encriptString = CryptographicHelper.Encryptor("citsedusuite", DbConstants.EncryptionKey);
            //WebMail.Password = CryptographicHelper.DecryptFromBase64String(encriptString, DbConstants.EncryptionKey); ;

            ////Sender email address.  
            //WebMail.From = "edusuitemail@gmail.com";

            ////Send email  
            //WebMail.Send(to: model.EmailTo, subject: model.EmailSubject, body: model.EmailBody, filesToAttach: model.EmailAttachment, isBodyHtml: true);
        }


    }
}