using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using PetaPoco;
using System.Transactions;
using Models._Utils;
using Models._PetaPoco;
using Models._CrystalReport;
using System.Net.Configuration;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using Models._Sap;
using SAPbobsCOM;
using static DotNetOpenAuth.OpenId.Extensions.AttributeExchange.WellKnownAttributes;

namespace Models.Report.ApprovalDecision
{

    #region Models
    public class ApprovalDecisionModel
    {

        public int _UserId { get; set; }

        public int Id { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? Originator { get; set; }

        public List<ApprovalDecision_ApprovalModel> ListApprovals_ = new List<ApprovalDecision_ApprovalModel>();

        public ApprovalDecision_Approvals DetailApprovals_ { get; set; }

        public string[] DocumentTicks_ { get; set; }

    }

    public class ApprovalDecision_ApprovalModel
    {
        public long? ApprDetId { get; set; }
        public string TransType { get; set; }
        public string TransId { get; set; }
        public string TransName { get; set; }
        public string TransNo { get; set; }
        public DateTime? TransDate { get; set; }
        public string Originator { get; set; }
        public string TemplateName { get; set; }
        public string StageName { get; set; }
        public string Decision { get; set; }
        public string Remarks { get; set; }
        public string DocRemarks { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Currency { get; set; }
        public decimal? AmountLc { get; set; }
    }

    public class ApprovalDecision_Approvals
    {
        public List<int> deletedRowKeys { get; set; }
        public List<ApprovalDecision_ApprovalModel> insertedRowValues { get; set; }
        public List<ApprovalDecision_ApprovalModel> modifiedRowValues { get; set; }
    }

    public class ApprovalDetailModel
    {
        public long AppId { get; set; }
        public long TransId { get; set; }
        public string TransType { get; set; }
        public string TransNo { get; set; }
        public int ApproverStep { get; set; }
        public string ApproverName { get; set; }
        public string AprroverPosition { get; set; }
        public string ApproverAction { get; set; }
        public string ApproverRemarks { get; set; }
        public DateTime ActionDate { get; set; }
        public string UserEmail { get; set; }
        public string AppStatus { get; set; }
    }


    #endregion

    #region Services

    public class ApprovalDecisionService
    {
        public ApprovalDecisionModel GetNewModel(int userId)
        {
            ApprovalDecisionModel model = new ApprovalDecisionModel();
            model.Originator = -1;

            return model;
        }

        public List<ApprovalDecision_ApprovalModel> Find(int? UserId, DateTime? DateFrom, DateTime? DateTo, int? Originator)
        {
            string ssql = ";EXEC SpApprovalDecision_GetApproval @0,@1,@2,@3 ";
            return DbProvider.dbApp.Fetch<ApprovalDecision_ApprovalModel>(ssql, UserId, DateFrom, DateTo, Originator);
        }

        //public ApprovalDecisionCheckAgingModel ApprovalDecision_CheckAgingByCustomerCode(int userId, string CustomerCode = "")
        //{
        //    ApprovalDecisionCheckAgingModel model = null;

        //    if (CustomerCode != "")
        //    {
        //        string ssql = ";EXEC SpApprovalDecision_GetAgingByCustomer @0 ";
        //        model = DbProvider.dbApp.SingleOrDefault<ApprovalDecisionCheckAgingModel>(ssql, CustomerCode);

        //    }
        //    return model;
        //}


        public void Update(ApprovalDecisionModel model, string action = "")
        {
            SAPbobsCOM.Company oCompany = null;
            try
            {
                oCompany = SAPCachedCompany.GetCompany();
                if (model.DocumentTicks_ == null)
                {
                }
                else if (model.DocumentTicks_.Length == 0)
                {
                }
                else
                {
                    string flagNo = Guid.NewGuid().ToString();

                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        for (var i = 0; i < model.DocumentTicks_.Length; i++)
                        {
                            var apprDetId = model.DocumentTicks_[i];
                            string remarks = "";
                            if (model.DetailApprovals_ != null)
                            {
                                if (model.DetailApprovals_.modifiedRowValues != null)
                                {
                                    foreach (var approval in model.DetailApprovals_.modifiedRowValues)
                                    {
                                        if (apprDetId == approval.ApprDetId.ToString())
                                        {
                                            remarks = approval.Remarks;
                                            break;
                                        }
                                    }
                                }
                            }


                            string ssql = ";EXEC SpApprovalDecision_Update @0,@1,@2,@3,@4 ";
                            DbProvider.dbApp.Fetch<ApprovalDecision_ApprovalModel>(ssql, model._UserId, int.Parse(apprDetId), action, remarks, flagNo);

                        }
                        scope.Complete();
                    }

                    for (var i = 0; i < model.DocumentTicks_.Length; i++)
                    {
                        int apprDetId = int.Parse(model.DocumentTicks_[i]);

                        Approval.ApprovalPost(model._UserId, apprDetId);

                        Approval.SendEmailToUser(oCompany, apprDetId);

                    }


                }
                //throw new Exception("Test");
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                SapCompany.CleanUpGCCollect();
                SAPCachedCompany.Release(oCompany);
            }

        }

        public static void ApprovalEmail(List<ApprovalDetailModel> listModel)
        {

            var header = listModel[0];
            if (!string.IsNullOrEmpty(header.UserEmail))
            {
                string subject = "Approval Status Information";
                string userEmail = header.UserEmail;

                SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");

                string body = "Trans. Type : " + header.TransType.ToUpper()
                + "<br>Trans. No : " + header.TransNo
                + "<br>Status : " + header.AppStatus.ToUpper() + "<br>";
                foreach (var item in listModel)
                {
                    if (item.ApproverAction != "Waiting")
                    {
                        body += "<br>Action : " + item.ApproverAction
                        + "<br>Action Date : " + item.ActionDate
                        + "<br>Action Remarks : " + item.ApproverRemarks
                        + "<br>Action By : " + item.ApproverName + "<br>";
                    }

                }

                using (MailMessage mm = new MailMessage(smtpSection.From, userEmail))
                {
                    mm.Subject = subject;
                    mm.Body = body;
                    mm.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = smtpSection.Network.Host;
                    smtp.EnableSsl = smtpSection.Network.EnableSsl;
                    NetworkCredential networkCred = new NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);
                    smtp.UseDefaultCredentials = smtpSection.Network.DefaultCredentials;
                    smtp.Credentials = networkCred;
                    smtp.Port = smtpSection.Network.Port;
                    smtp.Send(mm);

                }
            }

        }

    }

    #endregion

}