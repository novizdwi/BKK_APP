using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PetaPoco;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Net.Configuration;
using Models._Utils;
using Models._PetaPoco;
using Models._Sap;
using SAPbobsCOM;
using System.Threading.Tasks;

namespace Models._Utils
{
    public class SendEmail
    {

        //Send Email To Approver
        public static async Task<Boolean> SendMessage(string emailTo, string subject, string body)
        {
            try
            {
                SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");
                if (smtpSection != null)
                {
                    if (!string.IsNullOrEmpty(smtpSection.From))
                    {
                        var sender = new MailAddress(smtpSection.From, "SAP BKK");
                        var receiver = new MailAddress(emailTo);
                        using (MailMessage mm = new MailMessage(sender, receiver))
                        {
                            if (!string.IsNullOrEmpty(subject))
                            {
                                mm.Subject = subject;
                            }

                            if (!string.IsNullOrEmpty(body))
                            {
                                mm.Body = body;
                            }

                            mm.IsBodyHtml = true;

                            SmtpClient smtp = new SmtpClient();
                            NetworkCredential networkCred = new NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);

                            smtp.Host = smtpSection.Network.Host;
                            smtp.EnableSsl = smtpSection.Network.EnableSsl;
                            smtp.UseDefaultCredentials = smtpSection.Network.DefaultCredentials;
                            smtp.Credentials = networkCred;
                            smtp.Port = smtpSection.Network.Port;
                            await smtp.SendMailAsync(mm);

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return true;

        }

    }

}