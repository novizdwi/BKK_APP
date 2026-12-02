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
using Models.Transaction.SettlementRequest;
using static DotNetOpenAuth.OpenId.Extensions.AttributeExchange.WellKnownAttributes;
using Models.Report.ApprovalStatus;

namespace Models.Transaction.SettlementExpense
{

    #region Models


    public class SettlementExpenseModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public string Branch_ { get; set; }

        public long? SettlementRequestId { get; set; }

        public string SettlementRequestTransNo { get; set; }

        public long? AdvanceRequestId { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        public string Outlet { get; set; }

        public string AdvanceRequestTransNo { get; set; }

        public long? AdvanceExpenseId { get; set; }

        public string AdvanceExpenseTransNo { get; set; }
        public string AdvanceRequestGroupId { get; set; }

        public string AdvanceRequestGroupTransNo { get; set; }

        public string AdvanceExpenseGroupId { get; set; }

        public string AdvanceExpenseGroupTransNo { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public decimal? AdvanceAmountTc { get; set; }
        public decimal? DiffTc { get; set; }  

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }

        //public string ProjectNo { get; set; }

        //public string ProjectCode { get; set; }
        [Required(ErrorMessage = "required")]
        public string Remark { get; set; }
        [Required(ErrorMessage = "required")]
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

        public List<SettlementExpense_ExpenseModel> ListExpense_ = new List<SettlementExpense_ExpenseModel>();
        public SettlementExpense_Expenses DetailExpenses_ { get; set; }

        public List<SettlementExpense_ActivityModel> ListActivity_ = new List<SettlementExpense_ActivityModel>();
        public SettlementExpense_Activitys DetailActivitys_ { get; set; }

        public List<SettlementRequest_AttachmentModel> ListAttachments_ = new List<SettlementRequest_AttachmentModel>();

    }

    public class SettlementExpense_ExpenseModel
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
        public decimal? AmountTc { get; set; } 
        public decimal? BaseAmountTc { get; set; } 


        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class SettlementExpense_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementExpense_ExpenseModel> insertedRowValues { get; set; }
        public List<SettlementExpense_ExpenseModel> modifiedRowValues { get; set; }
    }

    public class SettlementExpense_ActivityModel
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

    public class SettlementExpense_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementExpense_ActivityModel> insertedRowValues { get; set; }
        public List<SettlementExpense_ActivityModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class SettlementExpenseService
    {

        public long Add(SettlementExpenseModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_SettlementExpense tx_SettlementExpense = new Tx_SettlementExpense();

                    CopyProperty.CopyProperties(model, tx_SettlementExpense, false);

                    tx_SettlementExpense.TransType = "SettlementExpense";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "SettlementExpense",
                         Date = model.TransDate
                     }
                   );
                    tx_SettlementExpense.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_SettlementExpense.CreatedDate = dtModified;
                    tx_SettlementExpense.CreatedUser = model._UserId;
                    tx_SettlementExpense.ModifiedDate = dtModified;
                    tx_SettlementExpense.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_SettlementExpense);
                    keyValue = Id.ToString();

                    if (tx_SettlementExpense.SettlementRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpSettlementExpense_CopyFromSettlementRequest] @Id   ",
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

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementExpense), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementExpense", "after", typeof(Tx_SettlementExpense), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(SettlementExpenseModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_SettlementExpense), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementExpense", "before", typeof(Tx_SettlementExpense), "update", keyValue);


                    Tx_SettlementExpense tx_SettlementExpense = DbProvider.dbApp.SingleOrDefault<Tx_SettlementExpense>((Object)model.Id);

                    if (tx_SettlementExpense != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType" };
                        CopyProperty.CopyProperties(model, tx_SettlementExpense, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementExpense.ModifiedDate = dtModified;
                        tx_SettlementExpense.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_SettlementExpense, tx_SettlementExpense.getModifiedColumns().Keys);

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
                                    SettlementExpense_ExpenseModel item = new SettlementExpense_ExpenseModel();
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
                                    SettlementExpense_ActivityModel item = new SettlementExpense_ActivityModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementExpense), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementExpense", "after", typeof(Tx_SettlementExpense), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            SettlementExpenseModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementExpense), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementExpense", "before", typeof(Tx_SettlementExpense), "post", keyValue);

                //##LockMantap:Tx_SettlementExpense
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_SettlementExpense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_SettlementExpense_Expense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_SettlementExpense_Expense T0_ WHERE T0_.Id={0})   ;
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
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementExpense T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementExpense), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementExpense", "after", typeof(Tx_SettlementExpense), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya
                var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_SettlementExpense", keyValue);
                Approval.ApprovalProcedure(oCompany, userId, "SettlementExpense", "Tx_SettlementExpense", keyValue, deptCode);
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

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_SettlementExpense), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementExpense", "before", typeof(Tx_SettlementExpense), "cancel", keyValue);

                CancelPayment(oCompany, userId, Id);

                string sql1 = "UPDATE T0 SET   "
                       + " T0.Status='Cancel',"
                       + " T0.ModifiedUser=" + userId.ToString() + ","
                       + " T0.ModifiedDate=GETDATE() "
                       + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementExpense T0 "
                       + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_SettlementExpense), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementExpense", "after", typeof(Tx_SettlementExpense), "cancel", keyValue);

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

            rsOutgoingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementExpense_SapAddOutgoingPayment] '" + Id.ToString() + "'");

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
                    if (!string.IsNullOrEmpty(rsOutgoingPayment.Fields.Item("Hdr_TransferReference").Value.ToString()))
                    {
                        oOutgoingPayment.TransferReference = rsOutgoingPayment.Fields.Item("Hdr_TransferReference").Value.ToString();
                    }
                    if (!string.IsNullOrEmpty(rsOutgoingPayment.Fields.Item("Hdr_TransferDate").Value.ToString()))
                    {
                        oOutgoingPayment.TransferDate = (DateTime)rsOutgoingPayment.Fields.Item("Hdr_TransferDate").Value;
                    }
                    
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
        * add IncomingPayment  
        * ---------------------------------------
        */
        public bool AddIncomingPayment(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;

            SAPbobsCOM.Recordset rsIncomingPayment = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsIncomingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementExpense_SapAddIncomingPayment] '" + Id.ToString() + "'");

            if (!rsIncomingPayment.EoF)
            {
                SAPbobsCOM.Payments oIncomingPayment = (SAPbobsCOM.Payments)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);
                if (rsIncomingPayment.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oIncomingPayment.Series = int.Parse(rsIncomingPayment.Fields.Item("Hdr_Series").Value.ToString());
                }
                oIncomingPayment.DocType = BoRcptTypes.rAccount;
                oIncomingPayment.DocDate = (DateTime)rsIncomingPayment.Fields.Item("Hdr_DocDate").Value;
                oIncomingPayment.DueDate = (DateTime)rsIncomingPayment.Fields.Item("Hdr_DueDate").Value;
                oIncomingPayment.DocCurrency = rsIncomingPayment.Fields.Item("Hdr_DocCurrency").Value.ToString();
                oIncomingPayment.DocRate = double.Parse(rsIncomingPayment.Fields.Item("Hdr_DocRate").Value.ToString());

                oIncomingPayment.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsIncomingPayment.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oIncomingPayment.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsIncomingPayment.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oIncomingPayment.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsIncomingPayment.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();
                oIncomingPayment.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                int pmtLine = 0;

                if (double.Parse(rsIncomingPayment.Fields.Item("Hdr_CashSum").Value.ToString()) != 0)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsIncomingPayment.Fields.Item("Hdr_CashAccount").Value.ToString());

                    oIncomingPayment.CashAccount = CoaCode;
                    oIncomingPayment.CashSum = double.Parse(rsIncomingPayment.Fields.Item("Hdr_CashSum").Value.ToString());

                    if (rsIncomingPayment.Fields.Item("Hdr_IsCashRelevantCashFlow").Value.ToString() == "Y")
                    {
                        oIncomingPayment.PrimaryFormItems.SetCurrentLine(pmtLine);
                        oIncomingPayment.PrimaryFormItems.PaymentMeans = PaymentMeansTypeEnum.pmtCash;
                        oIncomingPayment.PrimaryFormItems.CashFlowLineItemID = int.Parse(rsIncomingPayment.Fields.Item("Hdr_CashCFWId").Value.ToString());
                        if (oIncomingPayment.DocCurrency == "IDR")
                        {
                            oIncomingPayment.PrimaryFormItems.AmountLC = double.Parse(rsIncomingPayment.Fields.Item("Hdr_CashSum").Value.ToString());
                        }
                        else
                        {
                            oIncomingPayment.PrimaryFormItems.AmountFC = double.Parse(rsIncomingPayment.Fields.Item("Hdr_CashSum").Value.ToString());
                        }
                        oIncomingPayment.PrimaryFormItems.Add();
                        pmtLine++;
                    }
                }

                if (double.Parse(rsIncomingPayment.Fields.Item("Hdr_TransferSum").Value.ToString()) != 0)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsIncomingPayment.Fields.Item("Hdr_TransferAccount").Value.ToString());

                    oIncomingPayment.TransferAccount = CoaCode;
                    oIncomingPayment.TransferSum = double.Parse(rsIncomingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                    oIncomingPayment.TransferReference = rsIncomingPayment.Fields.Item("Hdr_TransferReference").Value.ToString();
                    oIncomingPayment.TransferDate = (DateTime)rsIncomingPayment.Fields.Item("Hdr_TransferDate").Value;

                    if (rsIncomingPayment.Fields.Item("Hdr_IsTransferRelevantCashFlow").Value.ToString() == "Y")
                    {
                        oIncomingPayment.PrimaryFormItems.SetCurrentLine(pmtLine);
                        oIncomingPayment.PrimaryFormItems.PaymentMeans = PaymentMeansTypeEnum.pmtBankTransfer;
                        oIncomingPayment.PrimaryFormItems.CashFlowLineItemID = int.Parse(rsIncomingPayment.Fields.Item("Hdr_TransferCFWId").Value.ToString());
                        if (oIncomingPayment.DocCurrency == "IDR")
                        {
                            oIncomingPayment.PrimaryFormItems.AmountLC = double.Parse(rsIncomingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                        }
                        else
                        {
                            oIncomingPayment.PrimaryFormItems.AmountFC = double.Parse(rsIncomingPayment.Fields.Item("Hdr_TransferSum").Value.ToString());
                        }
                        oIncomingPayment.PrimaryFormItems.Add();
                        pmtLine++;
                    }
                }


                while (!rsIncomingPayment.EoF)
                {
                    string CoaCode = SapCompany.RetCoaCode(oCompany, rsIncomingPayment.Fields.Item("Det_AccountCode").Value.ToString());

                    oIncomingPayment.AccountPayments.AccountCode = CoaCode;
                    oIncomingPayment.AccountPayments.SumPaid = double.Parse(rsIncomingPayment.Fields.Item("Det_SumPaid").Value.ToString());
                    oIncomingPayment.AccountPayments.Decription = rsIncomingPayment.Fields.Item("Det_Decription").Value.ToString();

                    if (rsIncomingPayment.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProjectCode = rsIncomingPayment.Fields.Item("Det_ProjectCode").Value.ToString();
                    }


                    if (rsIncomingPayment.Fields.Item("Det_ProfitCenter").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProfitCenter = rsIncomingPayment.Fields.Item("Det_ProfitCenter").Value.ToString();
                    }

                    if (rsIncomingPayment.Fields.Item("Det_ProfitCenter2").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProfitCenter2 = rsIncomingPayment.Fields.Item("Det_ProfitCenter2").Value.ToString();
                    }

                    if (rsIncomingPayment.Fields.Item("Det_ProfitCenter3").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProfitCenter3 = rsIncomingPayment.Fields.Item("Det_ProfitCenter3").Value.ToString();
                    }

                    if (rsIncomingPayment.Fields.Item("Det_ProfitCenter4").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProfitCenter4 = rsIncomingPayment.Fields.Item("Det_ProfitCenter4").Value.ToString();
                    }

                    if (rsIncomingPayment.Fields.Item("Det_ProfitCenter5").Value.ToString() != "")
                    {
                        oIncomingPayment.AccountPayments.ProfitCenter5 = rsIncomingPayment.Fields.Item("Det_ProfitCenter5").Value.ToString();
                    }


                    oIncomingPayment.AccountPayments.Add();


                    rsIncomingPayment.MoveNext();
                }


                if (oIncomingPayment.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Incoming Payment | " + nErr.ToString() + "|" + errMsg);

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

            rsPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementExpense_SapCancelPayment] '" + Id.ToString() + "'");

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
                            SAPbobsCOM.Payments oIncomingPayment = (SAPbobsCOM.Payments)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                            oIncomingPayment.GetByKey(docEntry);

                            if (isCancelbyCurrentSystemDate == "Y")
                            {
                                if (oIncomingPayment.CancelbyCurrentSystemDate() != 0)
                                {
                                    nErr = oCompany.GetLastErrorCode();
                                    errMsg = oCompany.GetLastErrorDescription();
                                    throw new Exception("[VALIDATION] - Cancel Outgoing Payment |" + nErr.ToString() + "|" + errMsg);
                                }
                            }
                            else
                            {
                                if (oIncomingPayment.Cancel() != 0)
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


        public SettlementExpenseModel GetNewModel(int userId)
        {
            SettlementExpenseModel model = new SettlementExpenseModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft";
            return model;
        } 


        public SettlementExpenseModel GetById(int userId, long id = 0)
        {
            SettlementExpenseModel model = null;
            if (id != 0)
            {
                Tx_SettlementExpense tx_SettlementExpense;
                tx_SettlementExpense = DbProvider.dbApp.SingleOrDefault<Tx_SettlementExpense>((Object)id);

                if (tx_SettlementExpense != null)
                {
                    model = new SettlementExpenseModel();
                    CopyProperty.CopyProperties(tx_SettlementExpense, model, false);

                    model.ListExpense_ = this.GetSettlementExpense_Expense(id); 
                    model.ListActivity_ = this.GetSettlementExpense_Activity(id);
                    model.ListAttachments_ = this.GetSettlementRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<SettlementRequest_AttachmentModel> GetSettlementRequest_Attachments(long id = 0)
        {
            var requestService = new SettlementRequestService();
            var tx_model = DbProvider.dbApp.SingleOrDefault<Tx_SettlementExpense>((object)id);
            long requestId = (long)tx_model.SettlementRequestId;

            return requestService.GetSettlementRequest_Attachments(requestId);
        }

        public List<SettlementExpense_ExpenseModel> GetSettlementExpense_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementExpense_Expense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementExpense_ExpenseModel>(sql);
        }

        public List<SettlementExpense_ActivityModel> GetSettlementExpense_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementExpense_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementExpense_ActivityModel>(sql);
        }

        //        public SettlementExpenseModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        //        {
        //            SettlementExpenseModel model = null;
        //            if (CopyFromForm == "AdvanceExpense")
        //            {
        //                if (CopyFromId != 0)
        //                {
        //                    string ssql;
        //                    ssql = @"SELECT  TOP 1  T0.AdvanceRequestId, T0.AdvanceRequestTransNo, T0.Id AS AdvanceExpenseId, T0.ProjectCode, T0.TransNo AS AdvanceExpenseTransNo, 
        //                                T0.[TransDate] , 
        //                                'Draft' AS [Status]  ,
        //                                 ISNULL((SELECT SUM(T0_.AmountTc) AS AmountTc FROM Tx_AdvanceExpense_Expense T0_ WHERE T0_.Id=T0.Id),0)   AS AdvanceAmountTc,
        //                                 0.0 AS DiffTc
        //                            FROM Tx_AdvanceExpense T0    
        //                            WHERE T0.Id=@0 
        //                            ";

        //                    model = DbProvider.dbApp.SingleOrDefault<SettlementExpenseModel>(ssql, CopyFromId);
        //                    model.TransDate = DateTime.Now.Date;

        //                    ssql = "SELECT T0.* FROM Tx_AdvanceExpense_Expense T0   WHERE T0.Id=@0  ";
        //                    model.ListExpense_ = DbProvider.dbApp.Fetch<SettlementExpense_ExpenseModel>(ssql, CopyFromId);
        //                }

        //            }
        //            return model;
        //        }

        public SettlementExpenseModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            SettlementExpenseModel model = null;
            if (CopyFromForm == "SettlementRequest")
            {
                if (CopyFromId != 0)
                {
                    string ssql;
                    ssql = @"SELECT  TOP 1  
                                T0.Id AS SettlementRequestId, 
                                T1.Id AS AdvanceRequestId, 
                                ISNULL(
								(
									SELECT Id = STUFF((
									SELECT ',' + CONVERT(NVARCHAR,T0_.Id)
									FROM Tx_AdvanceRequestGroup T0_
									WHERE EXISTS(
									SELECT T1_.Id FROM Tx_AdvanceRequestGroup_Request T1_
									WHERE T1_.Id=T0_.Id AND T1_.BaseId=T1.Id
									)
									AND T0_.Status NOT IN ('Cancel')
									FOR XML PATH('')
									), 1, 1, '')	
								)
								,'') AS AdvanceRequestGroupId, 
                                ISNULL(
								(
									SELECT TransNo = STUFF((
									SELECT ',' + T0_.TransNo
									FROM Tx_AdvanceRequestGroup T0_
									WHERE EXISTS(
									SELECT T1_.Id FROM Tx_AdvanceRequestGroup_Request T1_
									WHERE T1_.Id=T0_.Id AND T1_.BaseId=T1.Id
									)
									AND T0_.Status NOT IN ('Cancel')
									FOR XML PATH('')
									), 1, 1, '')	 
								)
								,'') AS AdvanceRequestGroupTransNo,
                                ISNULL(
								(
									SELECT Id = STUFF((
									SELECT ',' + CONVERT(nvarchar,T0_.Id)
									FROM Tx_AdvanceExpenseGroup T0_
									WHERE EXISTS(
									SELECT T1_.Id FROM Tx_AdvanceExpenseGroup_Request T1_
									WHERE T1_.Id=T0_.Id AND T1_.ReqId=T1.Id
									)
									AND T0_.Status NOT IN ('Cancel')
									FOR XML PATH('')
									), 1, 1, '')	 
								)
								,'') AS AdvanceExpenseGroupId,
                                ISNULL(
								(
									SELECT TransNo = STUFF((
									SELECT ',' + T0_.TransNo
									FROM Tx_AdvanceExpenseGroup T0_
									WHERE EXISTS(
									SELECT T1_.Id FROM Tx_AdvanceExpenseGroup_Request T1_
									WHERE T1_.Id=T0_.Id AND T1_.ReqId=T1.Id
									)
									AND T0_.Status NOT IN ('Cancel')
									FOR XML PATH('')
									), 1, 1, '')	 
								)
								,'') AS AdvanceExpenseGroupTransNo,
                                T0.TransNo AS SettlementRequestTransNo, 
                                T1.TransNo AS AdvanceRequestTransNo,   
                                T1.PeriodeFromDate , T1.PeriodeToDate, T1.Lokasi, T1.Keperluan, T1.DepartmentCode , T0.Outlet ,
                                T0.[TransDate] , 
                                'Draft' AS [Status],
                                ISNULL((SELECT SUM(T0_.AmountTc) AS AmountTc FROM Tx_AdvanceRequest_Expense T0_ WHERE T0_.Id=T1.Id),0)  AS AdvanceAmountTc,
                                ISNULL((SELECT SUM(T0_.AmountTc) AS AmountTc FROM Tx_AdvanceRequest_Expense T0_ WHERE T0_.Id=T1.Id),0) - 
                                ISNULL((SELECT SUM(T0_.AmountTc) AS AmountTc FROM Tx_SettlementRequest_Expense T0_ WHERE T0_.Id=T0.Id),0) AS DiffTc,
                                T0.Remark, T0.Remark AS JrnlRemark
                            FROM Tx_SettlementRequest T0 
                            INNER JOIN Tx_AdvanceRequest T1 ON T1.Id = T0.AdvanceRequestId
                            WHERE T0.Id=@0 AND T0.Status = 'Posted'";
                    model = DbProvider.dbApp.SingleOrDefault<SettlementExpenseModel>(ssql, CopyFromId);
                        
                    if (model != null)
                    {
                        model.TransDate = DateTime.Now.Date;

                        ssql = "SELECT T0.*, T0.AmountTc AS BaseAmountTc FROM Tx_SettlementRequest_Expense T0   WHERE T0.Id=@0  ";
                        model.ListExpense_ = DbProvider.dbApp.Fetch<SettlementExpense_ExpenseModel>(ssql, CopyFromId);

                        ssql = "SELECT T0.*, T0.DetId AS BaseDetId FROM Tx_SettlementRequest_Activity T0   WHERE T0.Id=@0  ";
                        model.ListActivity_ = DbProvider.dbApp.Fetch<SettlementExpense_ActivityModel>(ssql, CopyFromId);

                        ssql = "SELECT T0.* FROM Tx_SettlementRequest_Attachment T0   WHERE T0.Id=@0  ";
                        model.ListAttachments_ = DbProvider.dbApp.Fetch<SettlementRequest_AttachmentModel>(ssql, CopyFromId);
                    }
                }

            }
            return model;
        }
        public SettlementExpenseModel NavFirst(int userId)
        {
            SettlementExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_SettlementExpense T0   WHERE T0.TransType = 'SettlementExpense' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public SettlementExpenseModel NavPrevious(int userId, long id = 0)
        {
            SettlementExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementExpense", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementExpense T0   WHERE T0.TransType = 'SettlementExpense' AND T0.Id<@Id ",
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

        public SettlementExpenseModel NavNext(int userId, long id = 0)
        {
            SettlementExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_SettlementExpense T0   WHERE T0.TransType = 'SettlementExpense' AND T0.Id>@Id ",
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

        public SettlementExpenseModel NavLast(int userId)
        {
            SettlementExpenseModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementExpense", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementExpense T0   WHERE T0.TransType = 'SettlementExpense' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Detail_Add(SettlementExpense_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementExpense_Expense tx_SettlementExpense_Expense = new Tx_SettlementExpense_Expense();

                    CopyProperty.CopyProperties(model, tx_SettlementExpense_Expense, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementExpense_Expense.Id = Id;
                    tx_SettlementExpense_Expense.CreatedDate = dtModified;
                    tx_SettlementExpense_Expense.CreatedUser = UserId;
                    tx_SettlementExpense_Expense.ModifiedDate = dtModified;
                    tx_SettlementExpense_Expense.ModifiedUser = UserId;

                    
                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementExpense_Expense); 
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SettlementExpense_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementExpense_Expense tx_SettlementExpense_Expense = DbProvider.dbApp.SingleOrDefault<Tx_SettlementExpense_Expense>((Object)model.DetId);

                    if (tx_SettlementExpense_Expense != null)
                    { 

                        tx_SettlementExpense_Expense.ExpenseId = model.ExpenseId; 
                        tx_SettlementExpense_Expense.AmountTc = model.AmountTc; 
                        tx_SettlementExpense_Expense.Description = model.Description;

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementExpense_Expense.ModifiedDate = dtModified;
                        tx_SettlementExpense_Expense.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementExpense_Expense, tx_SettlementExpense_Expense.getModifiedColumns().Keys);

                       
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementExpense_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementExpense_Expense>((Object)model.DetId);

                         

                        scope.Complete();
                    }

                }
            }
        }


        public long Detail_Add(SettlementExpense_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementExpense_Activity tx_SettlementExpense_Activity = new Tx_SettlementExpense_Activity();

                    CopyProperty.CopyProperties(model, tx_SettlementExpense_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementExpense_Activity.Id = Id;
                    tx_SettlementExpense_Activity.CreatedDate = dtModified;
                    tx_SettlementExpense_Activity.CreatedUser = UserId;
                    tx_SettlementExpense_Activity.ModifiedDate = dtModified;
                    tx_SettlementExpense_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementExpense_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SettlementExpense_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementExpense_Activity tx_SettlementExpense_Activity = DbProvider.dbApp.SingleOrDefault<Tx_SettlementExpense_Activity>((Object)model.DetId);

                    if (tx_SettlementExpense_Activity != null)
                    {
                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_SettlementExpense_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementExpense_Activity.ModifiedDate = dtModified;
                        tx_SettlementExpense_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementExpense_Activity, tx_SettlementExpense_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementExpense_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementExpense_Activity>((Object)model.DetId);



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