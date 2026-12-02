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
using static DotNetOpenAuth.OpenId.Extensions.AttributeExchange.WellKnownAttributes;
using Models.Report.ApprovalStatus;
using Models.Transaction.AdvanceRequestGroup;

namespace Models.Transaction.AdvanceExpense
{

    #region Models


    public class AdvanceExpenseModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public string Branch_ { get; set; }

        //[Required(ErrorMessage = "required")]
        public string IsReadySettlement { get; set; } 

        public long? AdvanceRequestId { get; set; }

        public string AdvanceRequestTransNo { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        //[Required(ErrorMessage = "required")]
        public string Outlet { get; set; }

        //public string ProjectNo { get; set; }

        //[Required(ErrorMessage = "required")]
        //public string ProjectCode { get; set; }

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
        public string TransferRefNo { get; set; }
        public decimal? TransferAmountTc { get; set; }
        public string IsTransferRelevantCashFlow { get; set; }
        public Int32? TransferCFWId { get; set; }
        public DateTime? PeriodeFromDate { get; set; }
        public DateTime? PeriodeToDate { get; set; }
        public string Lokasi { get; set; }
        public string Keperluan { get; set; }

        public List<AdvanceExpense_ExpenseModel> ListExpense_ = new List<AdvanceExpense_ExpenseModel>();
        public AdvanceExpense_Expenses DetailExpenses_ { get; set; }

        public List<AdvanceExpense_ActivityModel> ListActivity_ = new List<AdvanceExpense_ActivityModel>();
        public AdvanceExpense_Activitys DetailActivitys_ { get; set; }
        //Attachment dari Advance Request
        public List<AdvanceRequest_AttachmentModel> ListAttachments_ = new List<AdvanceRequest_AttachmentModel>();


    }

    public class AdvanceExpense_ExpenseModel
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

        public int? ExpenseId { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? BaseAmountTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? AmountTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class AdvanceExpense_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceExpense_ExpenseModel> insertedRowValues { get; set; }
        public List<AdvanceExpense_ExpenseModel> modifiedRowValues { get; set; }
    }

    public class AdvanceExpense_ActivityModel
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

    public class AdvanceExpense_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceExpense_ActivityModel> insertedRowValues { get; set; }
        public List<AdvanceExpense_ActivityModel> modifiedRowValues { get; set; }
    }

    public class AdvanceExpense_RequestModel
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
        public long ReqId { get; set; }
        public string ReqNo { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? BaseAmountTc { get; set; }
        public decimal? OutstandingTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? AmountTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class AdvanceExpense_Requests
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceExpense_RequestModel> insertedRowValues { get; set; }
        public List<AdvanceExpense_RequestModel> modifiedRowValues { get; set; }
    }


    #endregion

    #region Services

    public class AdvanceExpenseService
    {

        public long Add(AdvanceExpenseModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_AdvanceExpense tx_AdvanceExpense = new Tx_AdvanceExpense();

                    CopyProperty.CopyProperties(model, tx_AdvanceExpense, false);

                    tx_AdvanceExpense.TransType = "AdvanceExpense";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "AdvanceExpense",
                         Date = model.TransDate
                     }
                   );
                    tx_AdvanceExpense.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_AdvanceExpense.CreatedDate = dtModified;
                    tx_AdvanceExpense.CreatedUser = model._UserId;
                    tx_AdvanceExpense.ModifiedDate = dtModified;
                    tx_AdvanceExpense.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_AdvanceExpense);
                    keyValue = Id.ToString();

                    if (tx_AdvanceExpense.AdvanceRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpAdvanceExpense_CopyFromAdvanceRequest] @Id   ",
                             new
                             {
                                 Id = Id
                             }
                         );

                        DbProvider.dbApp.Execute(ssqlCopyFrom);

                    }

                    //if (model.DetailExpenses_ != null)
                    //{
                    //    foreach (var product in model.DetailExpenses_.insertedRowValues)
                    //    {
                    //        Detail_Add(product, Id, model._UserId);
                    //    }
                    //}

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceExpense), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceExpense", "after", typeof(Tx_AdvanceExpense), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(AdvanceExpenseModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_AdvanceExpense), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceExpense", "before", typeof(Tx_AdvanceExpense), "update", keyValue);


                    Tx_AdvanceExpense tx_AdvanceExpense = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceExpense>((Object)model.Id);

                    if (tx_AdvanceExpense != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType","IsReadySettlement" };
                        CopyProperty.CopyProperties(model, tx_AdvanceExpense, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceExpense.ModifiedDate = dtModified;
                        tx_AdvanceExpense.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_AdvanceExpense, tx_AdvanceExpense.getModifiedColumns().Keys);

                        if (model.DetailExpenses_ != null)
                        {
                            if (model.DetailExpenses_.insertedRowValues != null)
                            {
                                foreach (var product in model.DetailExpenses_.insertedRowValues)
                                {
                                    Detail_Add(product, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailExpenses_.modifiedRowValues != null)
                            {
                                foreach (var product in model.DetailExpenses_.modifiedRowValues)
                                {
                                    Detail_Update(product, model._UserId);
                                }
                            }

                            if (model.DetailExpenses_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailExpenses_.deletedRowKeys)
                                {
                                    AdvanceExpense_ExpenseModel item = new AdvanceExpense_ExpenseModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if (model.DetailActivitys_ != null)
                        {
                            if (model.DetailActivitys_.insertedRowValues != null)
                            {
                                foreach (var product in model.DetailActivitys_.insertedRowValues)
                                {
                                    Detail_Add(product, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.modifiedRowValues != null)
                            {
                                foreach (var product in model.DetailActivitys_.modifiedRowValues)
                                {
                                    Detail_Update(product, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailActivitys_.deletedRowKeys)
                                {
                                    AdvanceExpense_ActivityModel item = new AdvanceExpense_ActivityModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceExpense), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceExpense", "after", typeof(Tx_AdvanceExpense), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            AdvanceExpenseModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceExpense), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceExpense", "before", typeof(Tx_AdvanceExpense), "post", keyValue);

                //##LockMantap:Tx_AdvanceExpense
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceExpense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceExpense_Expense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_AdvanceExpense_Expense T0_ WHERE T0_.Id={0})   ;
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
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceExpense T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceExpense), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceExpense", "after", typeof(Tx_AdvanceExpense), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya
                var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_AdvanceExpense", keyValue);
                Approval.ApprovalProcedure(oCompany, userId, "AdvanceExpense", "Tx_AdvanceExpense", keyValue, deptCode);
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

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_AdvanceExpense), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceExpense", "before", typeof(Tx_AdvanceExpense), "cancel", keyValue);

                CancelPayment(oCompany, userId, Id); 

                string sql1 = "UPDATE T0 SET   "
                       + " T0.Status='Cancel',"
                       + " T0.ModifiedUser=" + userId.ToString() + ","
                       + " T0.ModifiedDate=GETDATE() "
                       + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceExpense T0 "
                       + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_AdvanceExpense), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceExpense", "after", typeof(Tx_AdvanceExpense), "cancel", keyValue);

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

            rsOutgoingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceExpense_SapAddOutgoingPayment] '" + Id.ToString() + "'");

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

                    //oOutgoingPayment.UserFields.Fields.Item("U_IDU_TipeTransaksi").Value = "KKHO";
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

                    //oOutgoingPayment.UserFields.Fields.Item("U_IDU_TipeTransaksi").Value = "BKHO";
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

            rsPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceExpense_SapCancelPayment] '" + Id.ToString() + "'");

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


        public AdvanceExpenseModel GetNewModel(int userId)
        {
            AdvanceExpenseModel model = new AdvanceExpenseModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft"; 
            return model;
        } 

        public AdvanceExpenseModel GetById(int userId, long id = 0)
        {
            AdvanceExpenseModel model = null;
            if (id != 0)
            {
                //Tx_AdvanceExpense tx_AdvanceExpense;
                //tx_AdvanceExpense = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceExpense>((Object)id);
                var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceExpense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
                model = DbProvider.dbApp.Single<AdvanceExpenseModel>(sql);


                if (model != null)
                {
                    //model = new AdvanceExpenseModel();
                    //CopyProperty.CopyProperties(tx_AdvanceExpense, model, false);

                    model.ListExpense_ = this.GetAdvanceExpense_Expense(id); 
                    model.ListActivity_ = this.GetAdvanceExpense_Activity(id);
                    model.ListAttachments_ = this.GetAdvanceRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<AdvanceExpense_RequestModel> GetAdvanceExpense_Request(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceExpense_Request T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceExpense_RequestModel>(sql);
        }

        public List<AdvanceRequest_AttachmentModel> GetAdvanceRequest_Attachments(long id=0)
        {
            var requestService = new AdvanceRequestService();
            var tx_model = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceExpense>((object)id);
            long requestId = (long)tx_model.AdvanceRequestId;

            return requestService.GetAdvanceRequest_Attachments(requestId);
        }

        public List<AdvanceExpense_ExpenseModel> GetAdvanceExpense_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceExpense_Expense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceExpense_ExpenseModel>(sql);
        }

        public List<AdvanceExpense_ActivityModel> GetAdvanceExpense_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceExpense_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceExpense_ActivityModel>(sql);
        }

        public AdvanceExpenseModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            AdvanceExpenseModel model = null;
            if (CopyFromForm == "AdvanceRequest")
            {
                if (CopyFromId != 0)
                {                   
                    string ssql;
                    ssql = @"SELECT  TOP 1  T0.Id AS AdvanceRequestId, 
                                T0.Outlet , 
                                T0.DepartmentCode , 
                                T0.PeriodeFromDate , 
                                T0.PeriodeToDate, 
                                T0.Lokasi, 
                                T0.Keperluan, 
                                T0.TransNo AS AdvanceRequestTransNo, 
                                T0.[TransDate] , 
                                'Draft' AS [Status]  
                            FROM Tx_AdvanceRequest T0    
                            WHERE T0.Id=@0"; 

                    model = DbProvider.dbApp.SingleOrDefault<AdvanceExpenseModel>(ssql, CopyFromId);
                    model.TransDate = DateTime.Now.Date;

                    ssql = "SELECT T0.*, T0.AmountTc AS BaseAmountTc FROM Tx_AdvanceRequest_Expense T0   WHERE T0.Id=@0  ";
                    model.ListExpense_ = DbProvider.dbApp.Fetch<AdvanceExpense_ExpenseModel>(ssql, CopyFromId);

                    ssql = "SELECT T0.* FROM Tx_AdvanceRequest_Activity T0   WHERE T0.Id=@0  ";
                    model.ListActivity_ = DbProvider.dbApp.Fetch<AdvanceExpense_ActivityModel>(ssql, CopyFromId);

                    ssql = "SELECT T0.* FROM Tx_AdvanceRequest_Attachment T0   WHERE T0.Id=@0  ";
                    model.ListAttachments_ = DbProvider.dbApp.Fetch<AdvanceRequest_AttachmentModel>(ssql, CopyFromId);

                }

            }
            return model;
        }

        public AdvanceExpenseModel NavFirst(int userId)
        {
            AdvanceExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceExpense T0   WHERE T0.TransType = 'AdvanceExpense' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public AdvanceExpenseModel NavPrevious(int userId, long id = 0)
        {
            AdvanceExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceExpense", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceExpense T0   WHERE T0.TransType = 'AdvanceExpense' AND T0.Id<@Id ",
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

        public AdvanceExpenseModel NavNext(int userId, long id = 0)
        {
            AdvanceExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceExpense T0   WHERE T0.TransType = 'AdvanceExpense' AND T0.Id>@Id ",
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

        public AdvanceExpenseModel NavLast(int userId)
        {
            AdvanceExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceExpense T0   WHERE T0.TransType = 'AdvanceExpense' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        
        //Detail Expense
        public long Detail_Add(AdvanceExpense_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceExpense_Expense tx_AdvanceExpense_Expense = new Tx_AdvanceExpense_Expense();

                    CopyProperty.CopyProperties(model, tx_AdvanceExpense_Expense, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceExpense_Expense.Id = Id;
                    tx_AdvanceExpense_Expense.CreatedDate = dtModified;
                    tx_AdvanceExpense_Expense.CreatedUser = UserId;
                    tx_AdvanceExpense_Expense.ModifiedDate = dtModified;
                    tx_AdvanceExpense_Expense.ModifiedUser = UserId;

                    
                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceExpense_Expense); 
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceExpense_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceExpense_Expense tx_AdvanceExpense_Expense = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceExpense_Expense>((Object)model.DetId);

                    if (tx_AdvanceExpense_Expense != null)
                    {


                        tx_AdvanceExpense_Expense.AmountTc = model.AmountTc;
                        tx_AdvanceExpense_Expense.Description = model.Description; 

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceExpense_Expense.ModifiedDate = dtModified;
                        tx_AdvanceExpense_Expense.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceExpense_Expense, tx_AdvanceExpense_Expense.getModifiedColumns().Keys);

                       
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceExpense_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceExpense_Expense>((Object)model.DetId);

                         

                        scope.Complete();
                    }

                }
            }
        }

        //Detail Activity
        public long Detail_Add(AdvanceExpense_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceExpense_Activity tx_AdvanceExpense_Activity = new Tx_AdvanceExpense_Activity();

                    CopyProperty.CopyProperties(model, tx_AdvanceExpense_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceExpense_Activity.Id = Id;
                    tx_AdvanceExpense_Activity.CreatedDate = dtModified;
                    tx_AdvanceExpense_Activity.CreatedUser = UserId;
                    tx_AdvanceExpense_Activity.ModifiedDate = dtModified;
                    tx_AdvanceExpense_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceExpense_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceExpense_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceExpense_Activity tx_AdvanceExpense_Activity = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceExpense_Activity>((Object)model.DetId);

                    if (tx_AdvanceExpense_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_AdvanceExpense_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceExpense_Activity.ModifiedDate = dtModified;
                        tx_AdvanceExpense_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceExpense_Activity, tx_AdvanceExpense_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceExpense_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceExpense_Activity>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

        public List<ApprovalStatus_DetailStatusModel> GetDetail(int? UserId, int? ApprId)
        {
            string ssql = ";EXEC SpApprovalStatus_GetDetail @0,@1  ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_DetailStatusModel>(ssql, UserId, ApprId);
        }

    }

    #endregion

}