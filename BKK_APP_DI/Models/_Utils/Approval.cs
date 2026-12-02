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
using Models.Transaction;
using static Models._Utils.SendEmail;
using System.IO;
using System.Threading.Tasks;
using Models.Transaction.AdvanceRequest;
using Models.Transaction.AdvanceExpense;
using Models.Transaction.AdvanceInventory;
using Models.Transaction.SettlementRequest;
using Models.Transaction.SettlementExpense;
using Models.Transaction.SettlementInventory;
using Models.Transaction.ClaimRequest;
using Models.Transaction.Claim;
using Models.Transaction.SellOut;
using DevExpress.Xpo.DB.Helpers;
using Models.Report.ApprovalStatus;
using Models.Report.ReportQuery;

namespace Models._Utils
{
    public class Approval
    {
        public class EmailTemplateModel
        {
            public string UserEmpName { get; set; }
            public string UserEmail { get; set; }
            public string ApproverCode { get; set; }
            public string ApproverName { get; set; }
            public int StepApproval { get; set; }
            public string Status { get; set; }
            public string ApprovalStatus { get; set; }
            public DateTime ActionDate { get; set; }
            public string Reason { get; set; }
            public string CustomerCode { get; set; }
            public string CustomerName { get; set; }
            public string DepartmentCode { get; set; }
            public int TransId { get; set; }
            public string TransNo { get; set; }
            public string TransType { get; set; }
            public string TransName { get; set; }
            public string Currency { get; set; }
            public decimal AmountTc { get; set; }
            public string Remarks { get; set; }
        }

        public static string GetMsgApproval()
        {
            return "Transactions need to be approved";
        }

        public static Boolean ApprovalProcedure(SAPbobsCOM.Company oCompany, int userId, string objectCode, string tableName, string id, string divCode)
        {

            var sqlApprovalStatus = "SELECT T0.ApprovalStatus FROM [" + DbProvider.dbApp_Name + "].dbo.[" + tableName + "] T0 WHERE T0.Id='" + id + "'";
            var approvalStatus = SapCompany.RetRstField(oCompany, sqlApprovalStatus);

            if (approvalStatus == "Approve") //jika sebelumnya sudah melalui approval; scenario nya user2 approver melakukan approve baru di add
            {
                oCompany.EndTransaction(BoWfTransOpt.wf_Commit);
            }

            //Jika Waiting, Reject : bisa langsung ke post tanpa melewati approval selama sudah memenuhi kondisi
            //else if ((approvalStatus == "Waiting") || (approvalStatus == "Reject"))
            else if (approvalStatus == "Waiting")
            {
                var sqlApproval = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "Y" + "','" + divCode + "'";
                var resultApproval = SapCompany.RetRstField(oCompany, sqlApproval);

                if (string.IsNullOrEmpty(resultApproval))
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                }
                else
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                }
            }
            else
            {
                var sqlApproval = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "Y" + "','" + divCode + "'";
                var resultApproval = SapCompany.RetRstField(oCompany, sqlApproval);

                if (string.IsNullOrEmpty(resultApproval))
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                }
                else
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_RollBack);

                    oCompany.StartTransaction();

                    sqlApproval = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "N" + "','" + divCode + "'";
                    resultApproval = SapCompany.RetRstField(oCompany, sqlApproval);
                    if (resultApproval == "Waiting")
                    {
                        sqlApproval = "UPDATE T0 SET T0.ApprovalStatus='Waiting' FROM [" + DbProvider.dbApp_Name + "].dbo.[" + tableName + "] T0 WHERE T0.Id='" + id + "'";
                        SapCompany.ExecuteQuery(oCompany, sqlApproval);
                    }

                    oCompany.EndTransaction(BoWfTransOpt.wf_Commit);

                    return true;
                }
            }


            return false;
        }

        public static Boolean ApprovalProcedure(int userId, string objectCode, string tableName, string id, string deptCode)
        {
            var sqlApprovalStatus = "SELECT T0.ApprovalStatus FROM [" + tableName + "] T0 WHERE T0.Id=@0"; //"SELECT TOP 1 ISNULL(T0.U_IDU_AirlineCode,'') AS AirlineCode FROM Tp_Airline T0 (NOLOCK) WHERE T0.U_IDU_TicketCode=@0 ORDER BY T0.U_IDU_AirlineCode ASC ";
            var approvalStatus = DbProvider.dbApp.ExecuteScalar<string>(sqlApprovalStatus, id);

            if (approvalStatus == "Approve") //jika sebelumnya sudah melalui approval; scenario nya user2 approver melakukan approve baru di add
            {
                return true;
            }
            //Jika Waiting, Reject : bisa langsung ke post tanpa melewati approval selama sudah memenuhi kondisi
            else if ((approvalStatus == "Waiting"))
            {
                var sqlApproval = "EXEC [SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "Y" + "','" + deptCode + "'";
                var resultApproval = DbProvider.dbApp.ExecuteScalar<string>(sqlApproval);

                if (string.IsNullOrEmpty(resultApproval))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                var sqlApproval = "EXEC [SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "Y" + "','" + deptCode + "'";
                var resultApproval = DbProvider.dbApp.ExecuteScalar<string>(sqlApproval);

                if (string.IsNullOrEmpty(resultApproval))
                {
                    return true;
                }
                else
                {
                    sqlApproval = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransApproval] '" + userId.ToString() + "','" + objectCode + "','" + id + "','" + "N" + "','" + deptCode + "'";
                    resultApproval = DbProvider.dbApp.ExecuteScalar<string>(sqlApproval);
                    if (resultApproval == "Waiting")
                    {
                        sqlApproval = "UPDATE T0 SET T0.ApprovalStatus='Waiting' FROM [" + tableName + "] T0 WHERE T0.Id='" + id + "'";
                        DbProvider.dbApp.ExecuteScalar<string>(sqlApproval);
                    }

                    return false;
                }
            }
        }

        public static Boolean ApprovalPost(int userId, int appDetId)
        {

            try
            {
                var sqlObjectCode = "SELECT T1.ObjectCode FROM [Tp_Approval_User] T0 " +
                                "INNER JOIN [Tp_Approval] T1 ON T1.Id=T0.Id " +
                                "WHERE T0.DetId=@0";
                var objectCode = DbProvider.dbApp.ExecuteScalar<string>(sqlObjectCode, appDetId);

                var sqlObjectId = "SELECT T1.ObjectId FROM [Tp_Approval_User] T0 " +
                                    "INNER JOIN [Tp_Approval] T1 ON T1.Id=T0.Id " +
                                    "WHERE T0.DetId=@0";
                long objectId = DbProvider.dbApp.ExecuteScalar<long>(sqlObjectId, appDetId);

                if (!string.IsNullOrEmpty(objectCode)) //jika sebelumnya sudah melalui approval; scenario nya user2 approver melakukan approve baru di add
                {
                    switch (objectCode)
                    {
                        case "AdvanceRequest":
                            AdvanceRequestService advanceRequestService = new AdvanceRequestService();
                            var advanceRequestModel = new AdvanceRequestModel();

                            advanceRequestModel = advanceRequestService.GetById(userId, objectId);

                            if (advanceRequestModel.ApprovalStatus == "Approve")
                            {
                                advanceRequestService.Post(userId, objectId);
                            }
                            break;
                        case "AdvanceExpense":
                            AdvanceExpenseService advanceExpenseService = new AdvanceExpenseService();
                            var advanceExpenseModel = new AdvanceExpenseModel();

                            advanceExpenseModel = advanceExpenseService.GetById(userId, objectId);

                            if (advanceExpenseModel.ApprovalStatus == "Approve")
                            {
                                advanceExpenseService.Post(userId, objectId);
                            }
                            break;
                        case "AdvanceInventory":
                            AdvanceInventoryService advanceInventoryService = new AdvanceInventoryService();
                            var advanceInventoryModel = new AdvanceInventoryModel();

                            advanceInventoryModel = advanceInventoryService.GetById(userId, objectId);

                            if (advanceInventoryModel.ApprovalStatus == "Approve")
                            {
                                advanceInventoryService.Post(userId, objectId);
                            }
                            break;
                        case "SettlementRequest":
                            SettlementRequestService settlementRequestService = new SettlementRequestService();
                            var settlementRequestModel = new SettlementRequestModel();

                            settlementRequestModel = settlementRequestService.GetById(userId, objectId);

                            if (settlementRequestModel.ApprovalStatus == "Approve")
                            {
                                settlementRequestService.Post(userId, objectId);
                            }
                            break;
                        case "SettlementExpense":
                            SettlementExpenseService settlementExpenseService = new SettlementExpenseService();
                            var settlementExpenseModel = new SettlementExpenseModel();

                            settlementExpenseModel = settlementExpenseService.GetById(userId, objectId);

                            if (settlementExpenseModel.ApprovalStatus == "Approve")
                            {
                                settlementExpenseService.Post(userId, objectId);
                            }
                            break;
                        case "SettlementInventory":
                            SettlementInventoryService settlementInventoryService = new SettlementInventoryService();
                            var settlementInventoryModel = new SettlementInventoryModel();

                            settlementInventoryModel = settlementInventoryService.GetById(userId, objectId);

                            if (settlementInventoryModel.ApprovalStatus == "Approve")
                            {
                                settlementInventoryService.Post(userId, objectId);
                            }
                            break;
                        case "ClaimRequest":
                            ClaimRequestService claimRequestService = new ClaimRequestService();
                            var claimRequestModel = new ClaimRequestModel();

                            claimRequestModel = claimRequestService.GetById(userId, objectId);

                            if (claimRequestModel.ApprovalStatus == "Approve")
                            {
                                claimRequestService.Post(userId, objectId);
                            }
                            break;
                        case "Claim":
                            ClaimService claimExpenseService = new ClaimService();
                            var claimModel = new ClaimModel();

                            claimModel = claimExpenseService.GetById(userId, objectId);

                            if (claimModel.ApprovalStatus == "Approve")
                            {
                                claimExpenseService.Post(userId, objectId);
                            }
                            break;
                        case "SellOut":
                            SellOutService sellOutService = new SellOutService();
                            var sellOutModel = new SellOutModel();

                            sellOutModel = sellOutService.GetById(userId, objectId);

                            if (sellOutModel.ApprovalStatus == "Approve")
                            {
                                sellOutService.Post(userId, objectId);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return true;
        }

        //Send Email To User
        public static Boolean SendEmailToUser(SAPbobsCOM.Company oCompany, int appDetId)
        {

            try
            {

                //var sqlUserFin = "SELECT T0.Id, T0.Email FROM [" + DbProvider.dbApp_Name + "].dbo.[Tm_User] T0 " +
                //                    "INNER JOIN [" + DbProvider.dbApp_Name + "].dbo.[Tm_Role] T1 ON T1.Id=T0.RoleId " +
                //                    "WHERE T1.RoleName IN ('Finance')";
                //var rsEmailFin = SapCompany.GetRs(oCompany, sqlUserFin);

                string ssql1 = @"SELECT MAX(DetId) 
	                FROM Tp_Approval T0 
	                INNER JOIN Tp_Approval_User T1 ON T0.Id=T1.Id 
	                AND T1.Id   = (SELECT Tx_.Id FROM Tp_Approval_User Tx_ WHERE Tx_.DetId = @DetId)
                ";

                var sql1 = PetaPoco.Sql.Builder
                      .Append(ssql1,
                      new
                      {
                          DetId = appDetId
                      }
                  );
                var maxDetId = DbProvider.dbApp.SingleOrDefault<int>(sql1);

                var rsEmailFin = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpGetTopNextApproval] '" + appDetId + "'");

                List<string> finEmails = new List<string>();

                if (!rsEmailFin.EoF)
                {
                    while (!rsEmailFin.EoF)
                    {
                        if (!string.IsNullOrEmpty(rsEmailFin.Fields.Item("Email").Value.ToString()))
                        {
                            finEmails.Add(rsEmailFin.Fields.Item("Email").Value.ToString());
                        }
                        rsEmailFin.MoveNext();
                    }
                }

                var sqlEmail = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransApproval_SendEmailToUser] '" + appDetId.ToString() + "'";
                //resultApproval = SapCompany.RetRstField(oCompany, sqlApproval);
                var resultEmail = SapCompany.GetRs(oCompany, sqlEmail);

                if (!resultEmail.EoF)
                {
                    //Fetching Email Body Text from EmailTemplate File.  
                    string htmlCode = System.IO.File.ReadAllText(HttpContext.Current.Request.MapPath("~/Content/EmailTemplate/Index.html"));

                    string subject = resultEmail.Fields.Item("TransName").Value.ToString();
                    string userEmail = "";
                    string UserEmpName = "";
                    string url = HttpContext.Current.Request.Url.Scheme + "://"
                        + HttpContext.Current.Request.Url.Authority
                        + HttpContext.Current.Request.ApplicationPath.TrimEnd('/') + "/"
                        + resultEmail.Fields.Item("TransType").Value.ToString() + "/Detail/"
                        + resultEmail.Fields.Item("TransId").Value.ToString();
                    string baseUrl = HttpContext.Current.Request.Url.Scheme + "://"
                        + HttpContext.Current.Request.Url.Authority
                        + HttpContext.Current.Request.ApplicationPath.TrimEnd('/');
                    SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");
                    userEmail = resultEmail.Fields.Item("UserEmail").Value.ToString();
                    UserEmpName = resultEmail.Fields.Item("UserEmpName").Value.ToString();

                    string appStat = resultEmail.Fields.Item("ApprovalStatus").Value.ToString();
                    string preHeader = "Approval Status Information For : " + resultEmail.Fields.Item("TransNo").Value.ToString();
                    string header = "Approval Status Information";
                    string contentHead = "Dear Sir/Madam , Here is information about approval status The " + resultEmail.Fields.Item("TransName").Value.ToString() + " for: ";
                    string tableTransaction = "<table>"
                                        + "  <tr>"
                                        + "     <td> Trans. No </td>"
                                        + "     <td>: " + resultEmail.Fields.Item("TransNo").Value.ToString() + " </td>"
                                        + "  </tr>"
                                        + "  <tr>"
                                        + "     <td> Amount </td>"
                                        + "     <td>: " + resultEmail.Fields.Item("Currency").Value.ToString()
                                        + " " + resultEmail.Fields.Item("AmountTc").Value.ToString("N2") + " </td>"
                                        + "   </tr>"
                                        //+ "  <tr>"
                                        //+ "     <td> Bp Code </td>"
                                        //+ "     <td>: " + resultEmail.Fields.Item("CustomerCode").Value.ToString() + " </td>"
                                        //+ "   </tr>"
                                        //+ "  <tr>"
                                        //+ "     <td> Bp Name </td>"
                                        //+ "     <td>: " + resultEmail.Fields.Item("CustomerName").Value.ToString() + " </td>"
                                        //+ "   </tr>"
                                        + "  <tr>"
                                        + "     <td> Requester </td>"
                                        + "     <td>: " + UserEmpName + " </td>"
                                        + "   </tr>"
                                        + "  <tr>"
                                        + "     <td> Department </td>"
                                        + "     <td>: " + resultEmail.Fields.Item("DepartmentCode").Value.ToString() + " </td>"
                                        + "   </tr>"
                                        + "  <tr>"
                                        + "     <td> Doc. Remarks </td>"
                                        + "     <td>: " + resultEmail.Fields.Item("Remarks").Value.ToString() + " </td>"
                                        + "   </tr>"
                                        + "  <tr>"
                                        + "     <td><H3>Has been '" + appStat + "'</H3></td>"
                                        + "   </tr>"
                                        + " </table>"
                                        ;

                    string tableApproval = "<h3>Approval Detail</h3>"
                            + "<table border=\"2px\" style=\"text-align: center;\">"
                            + "  <tr>"
                            + "     <th> <small>Approver</small> </th>"
                            + "     <th> <small>Action</small> </th>"
                            + "     <th> <small>Action Date</small> </th>"
                            + "     <th> <small>Remarks</small> </th>"
                            + "  </tr>"
                            ;

                    while (!resultEmail.EoF)
                    {
                        tableApproval +=
                            "  <tr>"
                            + "     <td style=\"min-width: 80px;\"><small>" + resultEmail.Fields.Item("ApproverCode").Value.ToString() + " </small></td>"
                            + "     <td style=\"min-width: 80px;\"><small>" + resultEmail.Fields.Item("Status").Value.ToString() + " </small></td>"
                            + "     <td style=\"min-width: 80px;\"><small>" + resultEmail.Fields.Item("ActionDate").Value.ToString() + " </small></td>"
                            + "     <td style=\"min-width: 180px;\"><small>" + resultEmail.Fields.Item("Reason").Value.ToString() + " </small></td>"
                            + "   </tr>"

                            ;

                        resultEmail.MoveNext();
                    }

                    tableApproval += "</table>"
                        ;
                    string btnName = "Go To Transaction";
                    string contentDetail = tableTransaction + tableApproval;
                    //string contentDetail = tableTransaction ;

                    htmlCode = htmlCode.Replace("{preheader}", preHeader.Trim());
                    htmlCode = htmlCode.Replace("{header}", header.Trim());
                    htmlCode = htmlCode.Replace("{content-head}", contentHead.Trim());
                    htmlCode = htmlCode.Replace("{content-detail}", contentDetail.Trim());
                    htmlCode = htmlCode.Replace("{table-approval}", tableApproval.Trim());
                    htmlCode = htmlCode.Replace("{url}", url.Trim());
                    htmlCode = htmlCode.Replace("{btn-name}", btnName.Trim());
                    htmlCode = htmlCode.Replace("{base-url}", baseUrl.Trim());
                    htmlCode = htmlCode.Replace("{title}", subject.Trim());

                    if (!string.IsNullOrEmpty(userEmail) && appDetId == maxDetId)
                    {
                        _ = SendMessage(userEmail, subject, htmlCode);

                    }

                    if (!string.IsNullOrEmpty(appStat) )
                    {
                        if (finEmails.Count > 0)
                        {
                            foreach (var item in finEmails)
                            {
                                _ = SendMessage(item, subject, htmlCode);
                            }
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