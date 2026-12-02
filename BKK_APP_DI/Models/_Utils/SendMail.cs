using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
using System.Net.Mail;
using System.Web;

using Models._Sap;
using SAPbobsCOM;

namespace Models._Utils
{
    public class SendMail
    {

        public static void Send(SAPbobsCOM.Company oCompany, string EmailTo, string EmailSubject, string Body, string attach = null, int? UserId = null)
        {

            string emailFrom = GeneralGetList.GetEmailByUserId(oCompany, UserId);
            string pass = Encryption.Decrypt(GeneralGetList.GetEmailPasswordByUserId(oCompany, UserId));


            Send(emailFrom, pass, EmailTo, EmailSubject, Body, null, attach);
        }

        public static void Send(string EmailTo, string EmailSubject, string Body, string attach, int? UserId)
        {

            string emailFrom = GeneralGetList.GetEmailByUserId(UserId);
            string pass = Encryption.Decrypt(GeneralGetList.GetEmailPasswordByUserId(UserId));

            Send(emailFrom, pass, EmailTo, EmailSubject, Body, null, attach);
        }

        public static void Send(SAPbobsCOM.Company oCompany, string EmailTo, string EmailCc, string EmailSubject, string Body, string attach, int? UserId)
        {

            string emailFrom = GeneralGetList.GetEmailByUserId(oCompany, UserId);
            string pass = Encryption.Decrypt(GeneralGetList.GetEmailPasswordByUserId(oCompany, UserId));

            Send(emailFrom, pass, EmailTo, EmailSubject, Body, EmailCc, attach);
        }

        public static void Send(string EmailTo, string EmailCc, string EmailSubject, string Body, string attach, int? UserId)
        {

            string emailFrom = GeneralGetList.GetEmailByUserId(UserId);
            string pass = Encryption.Decrypt(GeneralGetList.GetEmailPasswordByUserId(UserId));

            Send(emailFrom, pass, EmailTo, EmailSubject, Body, EmailCc, attach);
        }

        public static void Send(string EmailFrom, string EmailTo, string EmailCc, string EmailSubject, string Body, string attach)
        {
            Send(EmailFrom, null, EmailTo, EmailSubject, Body, null, attach);
        }


        public static void Send(string EmailFrom, string PassFrom, string EmailTo, string EmailSubject, string Body, string EmailCc, string attach)
        {
            try
            {

                var message = new System.Net.Mail.MailMessage();
                //message.From = new MailAddress(EmailFrom); 
                message.From = new System.Net.Mail.MailAddress(EmailFrom);


                //message.To.Add(new MailAddress(EmailTo));
                if (!string.IsNullOrEmpty(EmailTo))
                {
                    var arrEmailTo = EmailTo.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);

                    if (arrEmailTo.Length > 1)
                    {
                        foreach (string m in arrEmailTo)
                        {
                            message.To.Add(new System.Net.Mail.MailAddress(m));
                        }
                    }
                    else
                    {
                        message.To.Add(new System.Net.Mail.MailAddress(arrEmailTo[0]));
                    }
                }

                if (!string.IsNullOrEmpty(EmailCc))
                {
                    var arrEmailCc = EmailCc.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                    if (arrEmailCc.Length > 1)
                    {
                        foreach (string m in arrEmailCc)
                        {
                            message.CC.Add(new System.Net.Mail.MailAddress(m));
                        }
                    }
                    else
                    {
                        message.CC.Add(new System.Net.Mail.MailAddress(arrEmailCc[0]));
                    }
                }



                message.Subject = EmailSubject;
                message.Body = Body;
                message.IsBodyHtml = true;



                if (!string.IsNullOrEmpty(attach))
                {
                    var arrAttach = attach.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);

                    if (arrAttach.Length > 1)
                    {
                        foreach (string m in arrAttach)
                        {
                            var filepath = HttpContext.Current.Request.MapPath(m);

                            var i = m.IndexOf("_") + 1;

                            string fileName = m.Substring(m.Length - (m.Length - i));

                            System.Net.Mail.Attachment attachment;
                            attachment = new System.Net.Mail.Attachment(filepath);
                            attachment.ContentDisposition.FileName = fileName;

                            message.Attachments.Add(attachment);
                        }
                    }
                    else
                    {
                        var m = arrAttach[0];
                        var filepath = HttpContext.Current.Request.MapPath(m);

                        var i = m.IndexOf("_") + 1;

                        string fileName = m.Substring(m.Length - (m.Length - i));

                        System.Net.Mail.Attachment attachment;
                        attachment = new System.Net.Mail.Attachment(filepath);
                        attachment.ContentDisposition.FileName = fileName;

                        message.Attachments.Add(attachment);

                    }
                }


                if (string.IsNullOrEmpty(EmailFrom))
                {
                    using (var smtp = new System.Net.Mail.SmtpClient())
                    {
                        smtp.Send(message);
                    }
                }
                else
                {
                    if (EmailFrom.Contains("bayubuanatravel.com") == true)
                    {
                        using (var smtp = new SmtpClient())
                        {

                            smtp.Host = "mail.bayubuanatravel.com";
                            smtp.Port = 587;// 465;
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                            smtp.EnableSsl = true;
                            //smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new System.Net.NetworkCredential(EmailFrom, PassFrom);

                            //karena tidak ter-record di 'sent forlder' maka di tambahkan di bcc saja
                            message.Bcc.Add(new System.Net.Mail.MailAddress(EmailFrom));

                            smtp.Send(message);
                        }

                    }
                    else
                    {
                        using (var smtp = new SmtpClient())
                        {
                            smtp.Host = "smtp.gmail.com";
                            smtp.Port = 587;

                            smtp.EnableSsl = true;
                            //smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new System.Net.NetworkCredential(EmailFrom, PassFrom);
                            smtp.Send(message);
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                throw new Exception("[VALIDATION]- Send Email : " + ex.Message);
            }

        }











    }




}