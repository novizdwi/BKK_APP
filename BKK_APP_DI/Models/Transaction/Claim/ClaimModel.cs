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

using Models._Sap;
using SAPbobsCOM;
using Models.Transaction.AdvanceRequest;
using Models.Transaction.ClaimRequest;
using static DotNetOpenAuth.OpenId.Extensions.AttributeExchange.WellKnownAttributes;
using Models.Report.ApprovalStatus;

namespace Models.Transaction.Claim
{

    #region Models


    public class ClaimModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public string Branch_ { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }
        public string Status { get; set; }
        public string ApprovalStatus { get; set; }
        public string Remark { get; set; }
        public string JrnlRemark { get; set; }
        public string CashCoaCode { get; set; }
        public string CashCoaName { get; set; }
        public decimal? CashAmountTc { get; set; }
        public string IsCashRelevantCashFlow { get; set; }
        public Int32? CashCFWId { get; set; }
        public string TransferCoaCode { get; set; }
        public string TransferCoaName { get; set; }
        public DateTime? TransferDate { get; set; }
        public decimal? TotalRequestAmount { get; set; }
        public string TransferRefNo { get; set; }
        public decimal? TransferAmountTc { get; set; }
        public string IsTransferRelevantCashFlow { get; set; }
        public Int32? TransferCFWId { get; set; }

        public List<Claim_ExpenseModel> ListExpense_ = new List<Claim_ExpenseModel>();
        public Claim_Expenses ClaimExpenses_ { get; set; }
    }

    public class Claim_ExpenseModel 
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }
        public int _UserId { get; set; }

        public string Branch_ { get; set; }

        public long Id { get; set; }
        public long ClaimExpenseId { get; set; }
        public long BaseId { get; set; }
        public string BaseTransNo { get; set; }
        public string DepartmentCode { get; set; }
        public string ProjectNo { get; set; }
        public string ProjectCode { get; set; }
        public string Outlet { get; set; }
        public string Lokasi { get; set; }
        public string Keperluan { get; set; }
        public string Remark { get; set; }
        public DateTime? PeriodeFromDate { get; set; }
        public DateTime? PeriodeToDate { get; set; }
        public decimal? RequestAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public int? Qty { get; set; }

        public List<Claim_ExpenseDetailModel> ListExpense_ = new List<Claim_ExpenseDetailModel>();
        public Claim_ExpenseDetails ClaimDetailExpenses_ { get; set; }

        public List<ClaimRequest_AttachmentModel> ListAttachments_ = new List<ClaimRequest_AttachmentModel>();
        public List<ClaimRequest_ActivityModel> ListActivity_ = new List<ClaimRequest_ActivityModel>();
    }
    public class Claim_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<Claim_ExpenseModel> insertedRowValues { get; set; }
        public List<Claim_ExpenseModel> modifiedRowValues { get; set; }
    }

    public class Claim_ExpenseDetailModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }
        public long Id { get; set; }
        public long ClaimExpenseId { get; set; }
        public long ClaimExpenseDetId { get; set; }
        public long BaseId { get; set; }

        public long BaseDetId { get; set; }

        public int? ExpenseId { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? AmountTc { get; set; }
        //[Required(ErrorMessage = "required")]
        public decimal? BaseAmountTc { get; set; }


        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class Claim_ExpenseDetails
    {
        public List<long> deletedRowKeys { get; set; }
        public List<Claim_ExpenseDetailModel> insertedRowValues { get; set; }
        public List<Claim_ExpenseDetailModel> modifiedRowValues { get; set; }
    }

    public class Claim_ActivityModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public long Id { get; set; }

        public long DetId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Activity { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
    }

    public class Claim_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<Claim_ActivityModel> insertedRowValues { get; set; }
        public List<Claim_ActivityModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class ClaimService
    {

        public long Add(ClaimModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_Claim tx_Claim = new Tx_Claim();

                    CopyProperty.CopyProperties(model, tx_Claim, false);

                    tx_Claim.TransType = "Claim";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "Claim",
                         Date = model.TransDate
                     }
                   );
                    tx_Claim.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_Claim.CreatedDate = dtModified;
                    tx_Claim.CreatedUser = model._UserId;
                    tx_Claim.ModifiedDate = dtModified;
                    tx_Claim.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_Claim);
                    keyValue = Id.ToString();

                    SpNotif.SpSysControllerTransNotif(model._UserId, "Claim", "after", typeof(Tx_Claim), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(ClaimModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_Claim T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_ClaimExpense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.ClaimExpenseId IN (SELECT T0_.ClaimExpenseId FROM Tx_ClaimExpense T0_ WHERE T0_.Id={0})   ;
                                    SELECT T0.Id FROM Tx_ClaimExpense_Detail T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.ClaimExpenseDetId IN (SELECT T0_.ClaimExpenseDetId FROM Tx_ClaimExpense_Detail T0_ WHERE T0_.Id={0})   ;
                                    ";
                    sqlLockRow = string.Format(sqlLockRow, keyValue);
                    DbProvider.dbApp.Execute(sqlLockRow);

                    SpNotif.SpSysControllerTransNotif(model._UserId, "Claim", "before", typeof(Tx_Claim), "update", keyValue);


                    Tx_Claim tx_Claim = DbProvider.dbApp.SingleOrDefault<Tx_Claim>((Object)model.Id);

                    if (tx_Claim != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType" };
                        CopyProperty.CopyProperties(model, tx_Claim, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_Claim.ModifiedDate = dtModified;
                        tx_Claim.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_Claim, tx_Claim.getModifiedColumns().Keys);

                        if (model.ClaimExpenses_ != null)
                        {
                            if (model.ClaimExpenses_.insertedRowValues != null)
                            {
                                foreach (var expense in model.ClaimExpenses_.insertedRowValues)
                                {
                                    Expense_Add(expense, model.Id, model._UserId);
                                }
                            }

                            if (model.ClaimExpenses_.modifiedRowValues != null)
                            {
                                foreach (var expense in model.ClaimExpenses_.modifiedRowValues)
                                {
                                    Expense_Update(expense, model._UserId);
                                }
                            }

                            if (model.ClaimExpenses_.deletedRowKeys != null)
                            {
                                foreach (var ClaimExpenseId in model.ClaimExpenses_.deletedRowKeys)
                                {
                                    Claim_ExpenseModel item = new Claim_ExpenseModel();
                                    item.ClaimExpenseId = ClaimExpenseId;
                                    Expense_Delete(item);
                                }
                            }
                        }
SpNotif.SpSysControllerTransNotif(model._UserId, "Claim", "after", typeof(Tx_Claim), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            ClaimModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_Claim), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "Claim", "before", typeof(Tx_Claim), "post", keyValue);

                //##LockMantap:Tx_Claim
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_Claim T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_ClaimExpense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.ClaimExpenseId IN (SELECT T0_.ClaimExpenseId FROM [{1}].DBO.Tx_ClaimExpense T0_ WHERE T0_.Id={0})   ;
                                    SELECT 1 AS Idu                                        
                                    ";
                sqlLockRow = string.Format(sqlLockRow, keyValue, DbProvider.dbApp_Name);
                //DbProvider.dbApp.Execute(sqlLockRow);
                SapCompany.ExecuteQuery(oCompany, sqlLockRow);
                //-------------------------------

                AddOutgoingPayment(oCompany, userId, Id);

                var sql1 = "UPDATE T0 SET   "
                    + " T0.Status='Posted',"
                    + " T0.IsAfterPosted ='Y',"
                    + " T0.ModifiedUser=" + userId.ToString() + ","
                    + " T0.ModifiedDate=GETDATE() "
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_Claim T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_Claim), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "Claim", "after", typeof(Tx_Claim), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya

                string ssql = "SELECT T0.* FROM DBO.Tx_ClaimExpense T0 WHERE T0.Id =@Id ";
                var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        Id = Id
                    }
                );

                //List<Claim_ExpenseModel> Expenses = DbProvider.dbApp.Fetch<Claim_ExpenseModel>(sql);
                //if (Expenses != null)
                //{
                //    foreach (var expense in Expenses)
                //    {
                //        var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_ClaimExpense", expense.ClaimExpenseId.ToString());
                //        Approval.ApprovalProcedure(oCompany, userId, "Claim", "Tx_Claim", keyValue, deptCode);
                //    }
                //}

                if (oCompany.InTransaction)
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                }

            }

            catch (Exception ex)
            {

                if (oCompany.InTransaction)
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                }

                throw ex;
            }
            finally
            {
                SapCompany.CleanUpGCCollect();
                SAPCachedCompany.Release(oCompany);
            }

        }


        public void Cancel(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();


            SAPbobsCOM.Company oCompany = SAPCachedCompany.GetCompany();

            try
            {


                oCompany.StartTransaction();

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_Claim), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "Claim", "before", typeof(Tx_Claim), "cancel", keyValue);

                CancelPayment(oCompany, userId, Id);

                string sql1 = "UPDATE T0 SET   "
                       + " T0.Status='Cancel',"
                       + " T0.ModifiedUser=" + userId.ToString() + ","
                       + " T0.ModifiedDate=GETDATE() "
                       + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_Claim T0 "
                       + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_Claim), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "Claim", "after", typeof(Tx_Claim), "cancel", keyValue);

                oCompany.EndTransaction(BoWfTransOpt.wf_Commit);

            }

            catch (Exception ex)
            {

                if (oCompany.InTransaction)
                {
                    oCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                }

                throw ex;
            }
            finally
            {
                SAPCachedCompany.Release(oCompany);
            }
        }

        /*
       * ---------------------------------------
       * add OutgoingPayment  
       * ---------------------------------------
       */
        public bool AddOutgoingPayment(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;

            SAPbobsCOM.Recordset rsOutgoingPayment = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsOutgoingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpClaim_SapAddOutgoingPayment] '" + Id.ToString() + "'");

            if (!rsOutgoingPayment.EoF)
            {
                SAPbobsCOM.Payments oOutgoingPayment = (SAPbobsCOM.Payments)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);
                if (rsOutgoingPayment.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oOutgoingPayment.Series = int.Parse(rsOutgoingPayment.Fields.Item("Hdr_Series").Value.ToString());
                }
                oOutgoingPayment.DocType = BoRcptTypes.rAccount;
                oOutgoingPayment.DocDate = (DateTime)rsOutgoingPayment.Fields.Item("Hdr_DocDate").Value;
                oOutgoingPayment.DueDate = (DateTime)rsOutgoingPayment.Fields.Item("Hdr_DueDate").Value;
                oOutgoingPayment.DocCurrency = rsOutgoingPayment.Fields.Item("Hdr_DocCurrency").Value.ToString();
                oOutgoingPayment.DocRate = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_DocRate").Value.ToString());
                oOutgoingPayment.Remarks = rsOutgoingPayment.Fields.Item("Hdr_Remark").Value.ToString();
                oOutgoingPayment.JournalRemarks = rsOutgoingPayment.Fields.Item("Hdr_JrnlRemark").Value.ToString();

                oOutgoingPayment.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsOutgoingPayment.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oOutgoingPayment.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsOutgoingPayment.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oOutgoingPayment.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsOutgoingPayment.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();
                oOutgoingPayment.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                int pmtLine = 0;

                if (double.Parse(rsOutgoingPayment.Fields.Item("Hdr_CashSum").Value.ToString()) != 0)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsOutgoingPayment.Fields.Item("Hdr_CashAccount").Value.ToString());

                    oOutgoingPayment.CashAccount = CoaCode;
                    oOutgoingPayment.CashSum = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_CashSum").Value.ToString());

                    if (rsOutgoingPayment.Fields.Item("Hdr_IsCashRelevantCashFlow").Value.ToString() == "Y")
                    {
                        oOutgoingPayment.PrimaryFormItems.SetCurrentLine(pmtLine);
                        oOutgoingPayment.PrimaryFormItems.PaymentMeans = PaymentMeansTypeEnum.pmtCash;
                        oOutgoingPayment.PrimaryFormItems.CashFlowLineItemID = int.Parse(rsOutgoingPayment.Fields.Item("Hdr_CashCFWId").Value.ToString());
                        if (oOutgoingPayment.DocCurrency == "IDR")
                        {
                            oOutgoingPayment.PrimaryFormItems.AmountLC = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_CashSum").Value.ToString());
                        }
                        else
                        {
                            oOutgoingPayment.PrimaryFormItems.AmountFC = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_CashSum").Value.ToString());
                        }
                        oOutgoingPayment.PrimaryFormItems.Add();
                    }
                    pmtLine++;
                }

                if (double.Parse(rsOutgoingPayment.Fields.Item("Hdr_TransferSum").Value.ToString()) != 0)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsOutgoingPayment.Fields.Item("Hdr_TransferAccount").Value.ToString());

                    oOutgoingPayment.TransferAccount = CoaCode;
                    oOutgoingPayment.TransferSum = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                    oOutgoingPayment.TransferReference = rsOutgoingPayment.Fields.Item("Hdr_TransferReference").Value.ToString();
                    oOutgoingPayment.TransferDate = (DateTime)rsOutgoingPayment.Fields.Item("Hdr_TransferDate").Value;

                    if (rsOutgoingPayment.Fields.Item("Hdr_IsTransferRelevantCashFlow").Value.ToString() == "Y")
                    {
                        oOutgoingPayment.PrimaryFormItems.SetCurrentLine(pmtLine);
                        oOutgoingPayment.PrimaryFormItems.PaymentMeans = PaymentMeansTypeEnum.pmtBankTransfer;
                        oOutgoingPayment.PrimaryFormItems.CashFlowLineItemID = int.Parse(rsOutgoingPayment.Fields.Item("Hdr_TransferCFWId").Value.ToString());
                        if (oOutgoingPayment.DocCurrency == "IDR")
                        {
                            oOutgoingPayment.PrimaryFormItems.AmountLC = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                        }
                        else
                        {
                            oOutgoingPayment.PrimaryFormItems.AmountFC = double.Parse(rsOutgoingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                        }
                        oOutgoingPayment.PrimaryFormItems.Add();
                    }
                    pmtLine++;
                }


                while (!rsOutgoingPayment.EoF)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsOutgoingPayment.Fields.Item("Det_AccountCode").Value.ToString());

                    oOutgoingPayment.AccountPayments.AccountCode = CoaCode;
                    oOutgoingPayment.AccountPayments.SumPaid = double.Parse(rsOutgoingPayment.Fields.Item("Det_SumPaid").Value.ToString());
                    oOutgoingPayment.AccountPayments.Decription = rsOutgoingPayment.Fields.Item("Det_Decription").Value.ToString();

                    if (rsOutgoingPayment.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProjectCode = rsOutgoingPayment.Fields.Item("Det_ProjectCode").Value.ToString();
                    }


                    if (rsOutgoingPayment.Fields.Item("Det_ProfitCenter").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProfitCenter = rsOutgoingPayment.Fields.Item("Det_ProfitCenter").Value.ToString();
                    }

                    if (rsOutgoingPayment.Fields.Item("Det_ProfitCenter2").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProfitCenter2 = rsOutgoingPayment.Fields.Item("Det_ProfitCenter2").Value.ToString();
                    }

                    if (rsOutgoingPayment.Fields.Item("Det_ProfitCenter3").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProfitCenter3 = rsOutgoingPayment.Fields.Item("Det_ProfitCenter3").Value.ToString();
                    }

                    if (rsOutgoingPayment.Fields.Item("Det_ProfitCenter4").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProfitCenter4 = rsOutgoingPayment.Fields.Item("Det_ProfitCenter4").Value.ToString();
                    }

                    if (rsOutgoingPayment.Fields.Item("Det_ProfitCenter5").Value.ToString() != "")
                    {
                        oOutgoingPayment.AccountPayments.ProfitCenter5 = rsOutgoingPayment.Fields.Item("Det_ProfitCenter5").Value.ToString();
                    }


                    oOutgoingPayment.AccountPayments.Add();


                    rsOutgoingPayment.MoveNext();
                }


                if (oOutgoingPayment.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Outgoing Payment | " + nErr.ToString() + "|" + errMsg);

                }


            }

            return true;
        }

        /*
       * ---------------------------------------
       * cancel Payment
       * ---------------------------------------
       */
        public bool CancelPayment(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsPayment = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpClaim_SapCancelPayment] '" + Id.ToString() + "'");

            if (!rsPayment.EoF)
            {
                while (!rsPayment.EoF)
                {
                    string objType = rsPayment.Fields.Item("Hdr_ObjType").Value.ToString();
                    int docEntry = int.Parse(rsPayment.Fields.Item("Hdr_DocEntry").Value.ToString());
                    string isCancelbyCurrentSystemDate = rsPayment.Fields.Item("Hdr_IsCancelbyCurrentSystemDate").Value.ToString();

                    if (docEntry != 0)
                    {
                        if (objType == "24")
                        {
                            SAPbobsCOM.Payments oIncomingPayment = (SAPbobsCOM.Payments)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);

                            oIncomingPayment.GetByKey(docEntry);

                            if (isCancelbyCurrentSystemDate == "Y")
                            {
                                if (oIncomingPayment.CancelbyCurrentSystemDate() != 0)
                                {
                                    nErr = oCompany.GetLastErrorCode();
                                    errMsg = oCompany.GetLastErrorDescription();
                                    throw new Exception("[VALIDATION] - Cancel Incoming Payment |" + nErr.ToString() + "|" + errMsg);
                                }
                            }
                            else
                            {
                                if (oIncomingPayment.Cancel() != 0)
                                {
                                    nErr = oCompany.GetLastErrorCode();
                                    errMsg = oCompany.GetLastErrorDescription();
                                    throw new Exception("[VALIDATION] - Cancel Incoming Payment |" + nErr.ToString() + "|" + errMsg);
                                }
                            }
                        }
                        else if (objType == "46")
                        {
                            SAPbobsCOM.Payments oOutgoingPayment = (SAPbobsCOM.Payments)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                            oOutgoingPayment.GetByKey(docEntry);

                            if (isCancelbyCurrentSystemDate == "Y")
                            {
                                if (oOutgoingPayment.CancelbyCurrentSystemDate() != 0)
                                {
                                    nErr = oCompany.GetLastErrorCode();
                                    errMsg = oCompany.GetLastErrorDescription();
                                    throw new Exception("[VALIDATION] - Cancel Outgoing Payment |" + nErr.ToString() + "|" + errMsg);
                                }
                            }
                            else
                            {
                                if (oOutgoingPayment.Cancel() != 0)
                                {
                                    nErr = oCompany.GetLastErrorCode();
                                    errMsg = oCompany.GetLastErrorDescription();
                                    throw new Exception("[VALIDATION] - Cancel Outgoing Payment |" + nErr.ToString() + "|" + errMsg);
                                }
                            }
                        }
                    }

                    rsPayment.MoveNext();
                }


            }

            return true;
        }

        public ClaimModel GetNewModel(int userId)
        {
            ClaimModel model = new ClaimModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft"; 
            return model;
        }

        

        public ClaimModel GetById(int userId, long id = 0)
        {
            ClaimModel model = null;
            if (id != 0)
            {
                Tx_Claim tx_Claim;
                tx_Claim = DbProvider.dbApp.SingleOrDefault<Tx_Claim>((Object)id);

                if (tx_Claim != null)
                {
                    model = new ClaimModel();
                    CopyProperty.CopyProperties(tx_Claim, model, false);

                    model.ListExpense_ = this.GetClaim_Expense(id);
                }
            }

            return model;
        }

        public List<Claim_ExpenseModel> GetClaim_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimExpense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<Claim_ExpenseModel>(sql);
        }

        public List<ClaimRequest_ActivityModel> GetClaim_Activity(long baseId = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimRequest_Activity T0 WHERE T0.Id=@BaseId ",
                     new
                     {
                         BaseId = baseId
                     }
                   );
            return DbProvider.dbApp.Fetch<ClaimRequest_ActivityModel>(sql);
        }

        public List<ClaimRequest_AttachmentModel> GetClaimRequest_Attachments(long baseId = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimRequest_Attachment T0 WHERE T0.Id=@BaseId ",
                     new
                     {
                         BaseId = baseId
                     }
                   );
            return DbProvider.dbApp.Fetch<ClaimRequest_AttachmentModel>(sql);
        }

        public bool ChooseExpense(int userId, long Id , String[] data)
        {
            if (data != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    SpNotif.SpSysControllerTransNotif(userId, "Claim", "before", typeof(Tx_Claim), "chooseItem", Id.ToString());
                    string sqlWhere;
                    if (data == null)
                    {
                        sqlWhere = "";
                    }
                    else if (data.Length == 0)
                    {
                        sqlWhere = "";
                    }
                    else
                    {
                        for (var i = 0; i < data.Length; i++)
                        {
                            data[i] = "'" + data[i].Replace("'", "''") + "'";
                        }

                        sqlWhere = string.Join(",", data);
                    }

                    DbProvider.dbApp.Execute(";EXEC [SpClaim_ChooseExpense] @0,@1,@2", userId, Id, sqlWhere);

                    SpNotif.SpSysControllerTransNotif(userId, "Claim", "after", typeof(Tx_Claim), "chooseItem", Id.ToString());
                    scope.Complete();
                }
            }
            return true;
            
        }
        
        public ClaimModel NavFirst(int userId)
        {
            ClaimModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "Claim", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_Claim T0   WHERE T0.TransType = 'Claim' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public ClaimModel NavPrevious(int userId, long id = 0)
        {
            ClaimModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "Claim", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_Claim T0   WHERE T0.TransType = 'Claim' AND T0.Id<@Id ",
                       new
                       {
                           Id = id
                       })
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            if (Id != null)
            {
                model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = this.NavFirst(userId);
            }



            return model;
        }

        public ClaimModel NavNext(int userId, long id = 0)
        {
            ClaimModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "Claim", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_Claim T0   WHERE T0.TransType = 'Claim' AND T0.Id>@Id ",
                      new
                      {
                          Id = id
                      })
                .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            if (Id != null)
            {
                model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = model = this.NavLast(userId);
            }

            return model;
        }

        public ClaimModel NavLast(int userId)
        {
            ClaimModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "Claim", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_Claim T0   WHERE T0.TransType = 'Claim' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Expense_Add(Claim_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    //Tx_ClaimExpense Tx_ClaimExpense = new Tx_ClaimExpense();

                    //CopyProperty.CopyProperties(model, Tx_ClaimExpense, false);


                    //DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    //Tx_ClaimExpense.Id = Id;
                    //Tx_ClaimExpense.CreatedDate = dtModified;
                    //Tx_ClaimExpense.CreatedUser = UserId;
                    //Tx_ClaimExpense.ModifiedDate = dtModified;
                    //Tx_ClaimExpense.ModifiedUser = UserId;

                    
                    //DetId = (long)DbProvider.dbApp.Insert(Tx_ClaimExpense); 
                    //scope.Complete();
                }
            }

            return DetId;

        }


        public void Expense_Update(Claim_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    //Tx_ClaimExpense Tx_ClaimExpense = DbProvider.dbApp.SingleOrDefault<Tx_ClaimExpense>((Object)model.DetId);

                    //if (Tx_ClaimExpense != null)
                    //{ 


                    //    Tx_ClaimExpense.Description = model.Description;

                    //    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    //    Tx_ClaimExpense.ModifiedDate = dtModified;
                    //    Tx_ClaimExpense.ModifiedUser = UserId;

                    //    DbProvider.dbApp.Update(Tx_ClaimExpense, Tx_ClaimExpense.getModifiedColumns().Keys);

                       
                    //}

                    //scope.Complete();

                }
            }
        }
        public void Expense_Delete(Claim_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.ClaimExpenseId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        string ssql = "SELECT ClaimExpenseDetId From Tx_ClaimExpense_Detail WHERE ClaimExpenseId = @ClaimExpenseId";
                        var sql = PetaPoco.Sql.Builder.Append(ssql,new{
                                    ClaimExpenseId = model.ClaimExpenseId
                            }
                        );

                        List<int> detIds = DbProvider.dbApp.Fetch<int>(sql);
                        if(detIds != null )
                        {
                            foreach(var detId in detIds)
                            {
                                DbProvider.dbApp.Delete<Tx_ClaimExpense_Detail>(detId);
                            }
                        }

                        DbProvider.dbApp.Delete<Tx_ClaimExpense>((Object)model.ClaimExpenseId);
                        scope.Complete();
                    }

                }
            }
        }

        public Claim_ExpenseModel UpdateItem_GetById(int userId, long claimExpenseId)
        {
            Claim_ExpenseModel model = null;
            if (claimExpenseId != 0 )
            {
                Tx_ClaimExpense tx_claimExpense;
                tx_claimExpense = DbProvider.dbApp.SingleOrDefault<Tx_ClaimExpense>((Object)claimExpenseId);
                if (tx_claimExpense != null)
                {
                    model = new Claim_ExpenseModel();
                    CopyProperty.CopyProperties(tx_claimExpense, model, false);

                    model.ListExpense_ = this.GetClaim_ExpenseDetail(model.ClaimExpenseId);
                    model.ListActivity_ = this.GetClaim_Activity(model.BaseId);
                    model.ListAttachments_ = this.GetClaimRequest_Attachments(model.BaseId);
                }
            }
            return model;
        }

        public List<Claim_ExpenseDetailModel> GetClaim_ExpenseDetail(long claimExpenseId)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimExpense_Detail T0 WHERE T0.ClaimExpenseId=@claimExpenseId ",
                     new
                     {
                         claimExpenseId = claimExpenseId
                     }
                   );
            return DbProvider.dbApp.Fetch<Claim_ExpenseDetailModel>(sql);
        }

        public List<ApprovalStatus_DetailStatusModel> GetDetail(int? UserId, int? ApprId)
        {
            string ssql = ";EXEC SpApprovalStatus_GetDetail @0,@1  ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_DetailStatusModel>(ssql, UserId, ApprId);
        }

        public void UpdateExpenseDetail(int userId, Claim_ExpenseModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_ClaimExpense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.ClaimExpenseId IN (SELECT T0_.ClaimExpenseId FROM Tx_ClaimExpense T0_ WHERE T0_.Id={0})   ;
                                    SELECT T0.Id FROM Tx_ClaimExpense_Detail T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.ClaimExpenseDetId IN (SELECT T0_.ClaimExpenseDetId FROM Tx_ClaimExpense_Detail T0_ WHERE T0_.Id={0})   ;
                                    ";
                    sqlLockRow = string.Format(sqlLockRow, keyValue);

                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_Claim), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "Claim", "before", typeof(Tx_Claim), "updateExpense", keyValue);
                    if(model.ClaimDetailExpenses_ != null)
                    {
                        if(model.ClaimDetailExpenses_.modifiedRowValues !=null)
                        {
                            foreach(var expenseDetail in model.ClaimDetailExpenses_.modifiedRowValues)
                            {
                                ExpenseDetail_Update(expenseDetail, model._UserId);
                            }
                        }

                        if(model.ClaimDetailExpenses_.deletedRowKeys !=null)
                        {
                            foreach(var ClaimExpenseDetId in model.ClaimDetailExpenses_.deletedRowKeys)
                            {
                                Claim_ExpenseDetailModel item = new Claim_ExpenseDetailModel();
                                item.ClaimExpenseDetId = ClaimExpenseDetId;
                                ExpenseDetail_Delete(item);

                            }
                        }
                    }
                    SpNotif.SpSysControllerTransNotif(model._UserId, "Claim", "after", typeof(Tx_Claim), "updateExpense", keyValue);

                    scope.Complete();
                }
            }
        }

        private void ExpenseDetail_Update(Claim_ExpenseDetailModel model, int userId)
        {

            if (model != null)
            {
                try { 
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        Tx_ClaimExpense_Detail Tx_ClaimExpense_Detail = DbProvider.dbApp.SingleOrDefault<Tx_ClaimExpense_Detail>((Object)model.ClaimExpenseDetId);
                        if (Tx_ClaimExpense_Detail != null)
                        {

                            Tx_ClaimExpense_Detail.ExpenseId = model.ExpenseId;
                            Tx_ClaimExpense_Detail.AmountTc = model.AmountTc;
                            Tx_ClaimExpense_Detail.Description = model.Description;
                            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                            Tx_ClaimExpense_Detail.ModifiedDate = dtModified;
                            Tx_ClaimExpense_Detail.ModifiedUser = userId;

                            DbProvider.dbApp.Update(Tx_ClaimExpense_Detail, Tx_ClaimExpense_Detail.getModifiedColumns().Keys);
                        }

                        scope.Complete();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("ExpenseDetail_Update: " + ex.ToString());
                }
            }
        }

        private void ExpenseDetail_Delete(Claim_ExpenseDetailModel model)
        {

            if (model != null)
            {
                if (model.ClaimExpenseDetId != 0)
                {
                    try 
                    { 
                        using (var scope = DbProvider.dbApp.GetTransaction())
                        {
                            DbProvider.dbApp.Delete<Tx_ClaimExpense_Detail>((Object)model.ClaimExpenseDetId);
                            scope.Complete();
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("ExpenseDetail_Delete : " + ex.ToString());
                    }
                }
            }
        }
    }
    #endregion

}