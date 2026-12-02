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

namespace Models.Transaction.AdvanceRequestGroup
{

    #region Models


    public class AdvanceRequestGroupModel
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
        //[Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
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

        public List<AdvanceRequestGroup_RequestModel> ListRequest_ = new List<AdvanceRequestGroup_RequestModel>();
        public AdvanceRequestGroup_Requests DetailRequests_ { get; set; }

    }

    public class AdvanceRequestGroup_RequestModel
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
        public long BaseId { get; set; }
        public string BaseNo { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? BaseAmountTc { get; set; }
        public decimal? OutstandingTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? AmountTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class AdvanceRequestGroup_Requests
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceRequestGroup_RequestModel> insertedRowValues { get; set; }
        public List<AdvanceRequestGroup_RequestModel> modifiedRowValues { get; set; }
    }

    


    #endregion

    #region Services

    public class AdvanceRequestGroupService
    {

        public long Add(AdvanceRequestGroupModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_AdvanceRequestGroup tx_AdvanceRequestGroup = new Tx_AdvanceRequestGroup();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequestGroup, false);

                    tx_AdvanceRequestGroup.TransType = "AdvanceRequestGroup";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "AdvanceRequestGroup",
                         Date = model.TransDate
                     }
                   );
                    tx_AdvanceRequestGroup.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_AdvanceRequestGroup.CreatedDate = dtModified;
                    tx_AdvanceRequestGroup.CreatedUser = model._UserId;
                    tx_AdvanceRequestGroup.ModifiedDate = dtModified;
                    tx_AdvanceRequestGroup.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_AdvanceRequestGroup);
                    keyValue = Id.ToString();

                    //if (tx_AdvanceRequestGroup.AdvanceRequestId != 0)
                    //{
                    //    var ssqlCopyFrom = PetaPoco.Sql.Builder
                    //     .Append(";EXEC [SpAdvanceRequestGroup_CopyFromAdvanceRequest] @Id   ",
                    //         new
                    //         {
                    //             Id = Id
                    //         }
                    //     );

                    //    DbProvider.dbApp.Execute(ssqlCopyFrom);

                    //}

                    //if (model.DetailExpenses_ != null)
                    //{
                    //    foreach (var product in model.DetailExpenses_.insertedRowValues)
                    //    {
                    //        Detail_Add(product, Id, model._UserId);
                    //    }
                    //}

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceRequestGroup), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequestGroup", "after", typeof(Tx_AdvanceRequestGroup), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(AdvanceRequestGroupModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_AdvanceRequestGroup), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequestGroup", "before", typeof(Tx_AdvanceRequestGroup), "update", keyValue);


                    Tx_AdvanceRequestGroup tx_AdvanceRequestGroup = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequestGroup>((Object)model.Id);

                    if (tx_AdvanceRequestGroup != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType","IsReadySettlement" };
                        CopyProperty.CopyProperties(model, tx_AdvanceRequestGroup, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequestGroup.ModifiedDate = dtModified;
                        tx_AdvanceRequestGroup.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequestGroup, tx_AdvanceRequestGroup.getModifiedColumns().Keys);

                        if (model.DetailRequests_ != null)
                        {
                            if (model.DetailRequests_.insertedRowValues != null)
                            {
                                foreach (var product in model.DetailRequests_.insertedRowValues)
                                {
                                    Detail_Add(product, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailRequests_.modifiedRowValues != null)
                            {
                                foreach (var product in model.DetailRequests_.modifiedRowValues)
                                {
                                    Detail_Update(product, model._UserId);
                                }
                            }

                            if (model.DetailRequests_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailRequests_.deletedRowKeys)
                                {
                                    AdvanceRequestGroup_RequestModel item = new AdvanceRequestGroup_RequestModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceRequestGroup), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequestGroup", "after", typeof(Tx_AdvanceRequestGroup), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            AdvanceRequestGroupModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceRequestGroup), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequestGroup", "before", typeof(Tx_AdvanceRequestGroup), "post", keyValue);

                //##LockMantap:Tx_AdvanceRequestGroup
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceRequestGroup T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceRequestGroup_Expense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_AdvanceRequestGroup_Expense T0_ WHERE T0_.Id={0})   ;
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
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceRequestGroup T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceRequestGroup), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequestGroup", "after", typeof(Tx_AdvanceRequestGroup), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya
                var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_AdvanceRequestGroup", keyValue);
                Approval.ApprovalProcedure(oCompany, userId, "AdvanceRequestGroup", "Tx_AdvanceRequestGroup", keyValue, deptCode);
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

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_AdvanceRequestGroup), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequestGroup", "before", typeof(Tx_AdvanceRequestGroup), "cancel", keyValue);

                CancelPayment(oCompany, userId, Id); 

                string sql1 = "UPDATE T0 SET   "
                       + " T0.Status='Cancel',"
                       + " T0.ModifiedUser=" + userId.ToString() + ","
                       + " T0.ModifiedDate=GETDATE() "
                       + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceRequestGroup T0 "
                       + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_AdvanceRequestGroup), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequestGroup", "after", typeof(Tx_AdvanceRequestGroup), "cancel", keyValue);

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

            rsOutgoingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceRequestGroup_SapAddOutgoingPayment] '" + Id.ToString() + "'");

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

            rsPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceRequestGroup_SapCancelPayment] '" + Id.ToString() + "'");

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


        public AdvanceRequestGroupModel GetNewModel(int userId)
        {
            AdvanceRequestGroupModel model = new AdvanceRequestGroupModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft";
            model.DepartmentCode = GeneralGetList.GetUserDepartmentByUserId(userId);
            return model;
        } 

        public AdvanceRequestGroupModel GetById(int userId, long id = 0)
        {
            AdvanceRequestGroupModel model = null;
            if (id != 0)
            {
                //Tx_AdvanceRequestGroup tx_AdvanceRequestGroup;
                //tx_AdvanceRequestGroup = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequestGroup>((Object)id);
                var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceRequestGroup T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
                model = DbProvider.dbApp.Single<AdvanceRequestGroupModel>(sql);


                if (model != null)
                {
                    //model = new AdvanceRequestGroupModel();
                    //CopyProperty.CopyProperties(tx_AdvanceRequestGroup, model, false);

                    model.ListRequest_ = this.GetAdvanceRequestGroup_Request(id); 
                    
                }
            }

            return model;
        }

        public List<AdvanceRequestGroup_RequestModel> GetAdvanceRequestGroup_Request(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceRequestGroup_Request T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceRequestGroup_RequestModel>(sql);
        }

        public AdvanceRequestGroupModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            AdvanceRequestGroupModel model = null;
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

                    model = DbProvider.dbApp.SingleOrDefault<AdvanceRequestGroupModel>(ssql, CopyFromId);
                    model.TransDate = DateTime.Now.Date;
                }

            }
            return model;
        }

        public AdvanceRequestGroupModel NavFirst(int userId)
        {
            AdvanceRequestGroupModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequestGroup T0   WHERE T0.TransType = 'AdvanceRequestGroup' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public AdvanceRequestGroupModel NavPrevious(int userId, long id = 0)
        {
            AdvanceRequestGroupModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequestGroup T0   WHERE T0.TransType = 'AdvanceRequestGroup' AND T0.Id<@Id ",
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

        public AdvanceRequestGroupModel NavNext(int userId, long id = 0)
        {
            AdvanceRequestGroupModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequestGroup T0   WHERE T0.TransType = 'AdvanceRequestGroup' AND T0.Id>@Id ",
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

        public AdvanceRequestGroupModel NavLast(int userId)
        {
            AdvanceRequestGroupModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequestGroup T0   WHERE T0.TransType = 'AdvanceRequestGroup' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        //Detail Request
        public long Detail_Add(AdvanceRequestGroup_RequestModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequestGroup_Request tx_AdvanceRequestGroup_Request = new Tx_AdvanceRequestGroup_Request();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequestGroup_Request, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceRequestGroup_Request.Id = Id;
                    tx_AdvanceRequestGroup_Request.CreatedDate = dtModified;
                    tx_AdvanceRequestGroup_Request.CreatedUser = UserId;
                    tx_AdvanceRequestGroup_Request.ModifiedDate = dtModified;
                    tx_AdvanceRequestGroup_Request.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceRequestGroup_Request);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceRequestGroup_RequestModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequestGroup_Request tx_AdvanceRequestGroup_Request = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequestGroup_Request>((Object)model.DetId);

                    if (tx_AdvanceRequestGroup_Request != null)
                    {


                        tx_AdvanceRequestGroup_Request.AmountTc = model.AmountTc;
                        tx_AdvanceRequestGroup_Request.Description = model.Description;

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequestGroup_Request.ModifiedDate = dtModified;
                        tx_AdvanceRequestGroup_Request.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequestGroup_Request, tx_AdvanceRequestGroup_Request.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceRequestGroup_RequestModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceRequestGroup_Request>((Object)model.DetId);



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

        public bool ChooseRequest(int UserId, long Id, string[] data)
        {

            if (data != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {


                    //##LockMantap:AdvanceRequestGroup
                    //-------------------------------
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_AdvanceRequestGroup T0 WITH(UPDLOCK, HOLDLOCK) WHERE T0.Id ={0};
                                    SELECT T0.Id FROM Tx_AdvanceRequestGroup_Request T0 WITH(UPDLOCK, HOLDLOCK) WHERE T0.DetId IN(SELECT T0_.DetId FROM Tx_AdvanceRequestGroup_Request T0_ WHERE T0_.Id={0})   ;
                                   
                                    ";

                    sqlLockRow = string.Format(sqlLockRow, Id.ToString());
                    DbProvider.dbApp.Execute(sqlLockRow);
                    //-------------------------------

                    SpNotif.SpSysControllerTransNotif(UserId, "AdvanceRequestGroup", "before", typeof(Tx_AdvanceRequestGroup), "ChooseRequest", Id.ToString());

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

                    DbProvider.dbApp.Execute(";EXEC [SpAdvanceRequestGroup_ChooseRequest] @0,@1,@2", UserId, Id, sqlWhere);


                    SpNotif.SpSysControllerTransNotif(UserId, "AdvanceRequestGroup", "after", typeof(Tx_AdvanceRequestGroup), "ChooseRequest", Id.ToString());

                    scope.Complete();
                }
            }
            return true;

        }

    }

    #endregion

}