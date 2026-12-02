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
using Models.Transaction.SettlementRequest;
using static DotNetOpenAuth.OpenId.Extensions.AttributeExchange.WellKnownAttributes;
using Models.Report.ApprovalStatus;
using Models.Transaction.AdvanceRequest;
using Models.Transaction.Claim;

namespace Models.Transaction.SettlementInventory
{

    #region Models


    public class SettlementInventoryModel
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

        public string AdvanceRequestTransNo { get; set; }

        public long? AdvanceInventoryId { get; set; }
        public string AdvanceInventoryTransNo { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        //[Required(ErrorMessage = "required")]
        public string Outlet { get; set; }
        public string BpCode { get; set; }
        public string BpName { get; set; }
        public string InTransitWhsCode { get; set; }
        public string Remark { get; set; }
        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }

        //public string ProjectNo { get; set; }

        //public string ProjectCode { get; set; }
        public string InventoryType { get; set; }

        public List<SettlementInventory_InventoryModel> ListInventory_ = new List<SettlementInventory_InventoryModel>();
        public SettlementInventory_Inventorys DetailInventorys_ { get; set; }

        public List<SettlementInventory_ActivityModel> ListActivity_ = new List<SettlementInventory_ActivityModel>();
        public SettlementInventory_Activities DetailActivities_ { get; set; }

        public List<SettlementRequest_AttachmentModel> ListAttachments_ = new List<SettlementRequest_AttachmentModel>();

    }

    public class SettlementInventory_Activities
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementInventory_ActivityModel> insertedRowValues { get; set; }
        public List<SettlementInventory_ActivityModel> modifiedRowValues { get; set; }
    }

    public class SettlementInventory_ActivityModel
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

    public class SettlementInventory_InventoryModel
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

        //[Required(ErrorMessage = "required")]
        public string ItemCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string ItemName { get; set; }

        public string SalUnitMsr { get; set; }
        public int UomEntry { get; set; }
        public decimal BaseQtyUom { get; set; }

        public string DistNumber { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? BaseQty { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? QtyIn { get; set; }

        //[Required(ErrorMessage = "required")]
        public string WhsCodeIn { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? QtyOut { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? QtyInvoice { get; set; }
        public decimal? SoQty { get; set; }

        public decimal? UnitPriceTc { get; set; }

        public decimal? LineTotalTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class SettlementInventory_Inventorys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementInventory_InventoryModel> insertedRowValues { get; set; }
        public List<SettlementInventory_InventoryModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class SettlementInventoryService
    {

        public long Add(SettlementInventoryModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_SettlementInventory tx_SettlementInventory = new Tx_SettlementInventory();

                    CopyProperty.CopyProperties(model, tx_SettlementInventory, false);

                    tx_SettlementInventory.TransType = "SettlementInventory";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "SettlementInventory",
                         Date = model.TransDate
                     }
                   );
                    tx_SettlementInventory.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_SettlementInventory.CreatedDate = dtModified;
                    tx_SettlementInventory.CreatedUser = model._UserId;
                    tx_SettlementInventory.ModifiedDate = dtModified;
                    tx_SettlementInventory.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_SettlementInventory);
                    keyValue = Id.ToString();

                    if (tx_SettlementInventory.AdvanceInventoryId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpSettlementInventory_CopyFromAdvanceInventory] @Id   ",
                             new
                             {
                                 Id = Id
                             }
                         );

                        DbProvider.dbApp.Execute(ssqlCopyFrom);

                    }

                    //if (model.DetailInventorys_ != null)
                    //{
                    //    foreach (var product in model.DetailInventorys_.insertedRowValues)
                    //    {
                    //        Detail_Add(product, Id, model._UserId);
                    //    }
                    //}

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementInventory), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementInventory", "after", typeof(Tx_SettlementInventory), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(SettlementInventoryModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_SettlementInventory), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementInventory", "before", typeof(Tx_SettlementInventory), "update", keyValue);


                    Tx_SettlementInventory tx_SettlementInventory = DbProvider.dbApp.SingleOrDefault<Tx_SettlementInventory>((Object)model.Id);

                    if (tx_SettlementInventory != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType" };
                        CopyProperty.CopyProperties(model, tx_SettlementInventory, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementInventory.ModifiedDate = dtModified;
                        tx_SettlementInventory.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_SettlementInventory, tx_SettlementInventory.getModifiedColumns().Keys);

                        if (model.DetailInventorys_ != null)
                        {
                            if (model.DetailInventorys_.insertedRowValues != null)
                            {
                                foreach (var product in model.DetailInventorys_.insertedRowValues)
                                {
                                    Detail_Add(product, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailInventorys_.modifiedRowValues != null)
                            {
                                foreach (var product in model.DetailInventorys_.modifiedRowValues)
                                {
                                    Detail_Update(product, model._UserId);
                                }
                            }

                            if (model.DetailInventorys_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailInventorys_.deletedRowKeys)
                                {
                                    SettlementInventory_InventoryModel item = new SettlementInventory_InventoryModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if(model.DetailActivities_ != null)
                        {
                            if (model.DetailActivities_.insertedRowValues != null)
                            {
                                foreach (var activity in model.DetailActivities_.insertedRowValues)
                                {
                                    Activity_Add(activity, model.Id, model._UserId);
                                }
                            }
                            if (model.DetailActivities_.modifiedRowValues != null)
                            {
                                foreach (var activity in model.DetailActivities_.modifiedRowValues)
                                {
                                    Activity_Update(activity, model._UserId);
                                }
                            }
                            if (model.DetailActivities_.deletedRowKeys != null)
                            {
                                foreach (var activity in model.DetailActivities_.deletedRowKeys)
                                {
                                    SettlementInventory_ActivityModel item = new SettlementInventory_ActivityModel();
                                    item.DetId = activity;
                                    Activity_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementInventory), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementInventory", "after", typeof(Tx_SettlementInventory), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            SettlementInventoryModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementInventory), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementInventory", "before", typeof(Tx_SettlementInventory), "post", keyValue);

                //##LockMantap:Tx_SettlementInventory
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_SettlementInventory T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_SettlementInventory_Inventory T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_SettlementInventory_Inventory T0_ WHERE T0_.Id={0})   ;
                                    SELECT 1 AS Idu                                        
                                    ";
                sqlLockRow = string.Format(sqlLockRow, keyValue, DbProvider.dbApp_Name);
                //DbProvider.dbApp.Execute(sqlLockRow);
                SapCompany.ExecuteQuery(oCompany, sqlLockRow);
                //-------------------------------

                AddInventoryTransfer(oCompany, userId, Id);
                AddGoodsIssue(oCompany, userId, Id);
                AddSalesOrder(oCompany, userId, Id);
                //AddArInvoice(oCompany, userId, Id);

                //throw new Exception("Testing");

                var sql1 = "UPDATE T0 SET   "
                    + " T0.Status='Posted',"
                    + " T0.IsAfterPosted ='Y',"
                    + " T0.ModifiedUser=" + userId.ToString() + ","
                    + " T0.ModifiedDate=GETDATE() "
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementInventory), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementInventory", "after", typeof(Tx_SettlementInventory), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya
                var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_SettlementInventory", keyValue);
                Approval.ApprovalProcedure(oCompany, userId, "SettlementInventory", "Tx_SettlementInventory", keyValue, deptCode);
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

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_SettlementInventory), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementInventory", "before", typeof(Tx_SettlementInventory), "cancel", keyValue);


                CancelInventoryTransfer(oCompany, userId, Id);
                CancelGoodsIssue(oCompany, userId, Id);
                CancelSalesOrder(oCompany, userId, Id);
                //CancelArInvoice(oCompany, userId, Id);

                var sql1 = "UPDATE T0 SET   "
                        + " T0.Status='Cancel',"
                        + " T0.ModifiedUser=" + userId.ToString() + ","
                        + " T0.ModifiedDate=GETDATE() "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_SettlementInventory), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "SettlementInventory", "after", typeof(Tx_SettlementInventory), "cancel", keyValue);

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
       * add Inventory Transfer
       * ---------------------------------------
       */
        public bool AddInventoryTransfer(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsInvRequest = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsInvRequest = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapAddInventoryTransfer] '" + Id.ToString() + "'");

            if (!rsInvRequest.EoF)
            {
                SAPbobsCOM.StockTransfer oInvTrans = (SAPbobsCOM.StockTransfer)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oStockTransfer);
                if (rsInvRequest.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oInvTrans.Series = int.Parse(rsInvRequest.Fields.Item("Hdr_Series").Value.ToString());
                }

                oInvTrans.DocDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDate").Value;
                oInvTrans.DueDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDueDate").Value;
                oInvTrans.TaxDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDate").Value;
                oInvTrans.SalesPersonCode = int.Parse(rsInvRequest.Fields.Item("Hdr_SalesPersonCode").Value.ToString());
                oInvTrans.Comments = rsInvRequest.Fields.Item("Hdr_Comments").Value.ToString();
                oInvTrans.FromWarehouse = rsInvRequest.Fields.Item("Hdr_FromWarehouseCode").Value.ToString();
                oInvTrans.ToWarehouse = rsInvRequest.Fields.Item("Hdr_ToWarehouseCode").Value.ToString();
                oInvTrans.Address = rsInvRequest.Fields.Item("Hdr_Address").Value.ToString();


                oInvTrans.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oInvTrans.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oInvTrans.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();
                oInvTrans.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                while (!rsInvRequest.EoF)
                {

                    oInvTrans.Lines.ItemCode = rsInvRequest.Fields.Item("Det_ItemCode").Value.ToString();

                    oInvTrans.Lines.Quantity = double.Parse(rsInvRequest.Fields.Item("Det_Quantity").Value.ToString());

                    oInvTrans.Lines.FromWarehouseCode = rsInvRequest.Fields.Item("Det_FromWarehouseCode").Value.ToString();

                    oInvTrans.Lines.WarehouseCode = rsInvRequest.Fields.Item("Det_WarehouseCode").Value.ToString();

                    oInvTrans.Lines.UseBaseUnits = BoYesNoEnum.tNO;

                    oInvTrans.Lines.UoMEntry = int.Parse(rsInvRequest.Fields.Item("Det_UomEntry").Value.ToString());

                    String batchNumbers = rsInvRequest.Fields.Item("Det_BatchNumbers").Value;
                    if (batchNumbers != null || batchNumbers != "")
                    {
                        oInvTrans.Lines.BatchNumbers.SetCurrentLine(0);
                        oInvTrans.Lines.BatchNumbers.BatchNumber = batchNumbers;
                        oInvTrans.Lines.BatchNumbers.Quantity = double.Parse(rsInvRequest.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsInvRequest.Fields.Item("Det_BaseQtyUom").Value.ToString());
                        oInvTrans.Lines.BatchNumbers.Add();

                    }

                    if (rsInvRequest.Fields.Item("Det_CostingCode").Value.ToString() != "")
                    {
                        oInvTrans.Lines.DistributionRule = rsInvRequest.Fields.Item("Det_CostingCode").Value.ToString();
                    }

                    if (rsInvRequest.Fields.Item("Det_CostingCode2").Value.ToString() != "")
                    {
                        oInvTrans.Lines.DistributionRule2 = rsInvRequest.Fields.Item("Det_CostingCode2").Value.ToString();
                    }

                    if (rsInvRequest.Fields.Item("Det_CostingCode3").Value.ToString() != "")
                    {
                        oInvTrans.Lines.DistributionRule3 = rsInvRequest.Fields.Item("Det_CostingCode3").Value.ToString();
                    }

                    if (rsInvRequest.Fields.Item("Det_CostingCode4").Value.ToString() != "")
                    {
                        oInvTrans.Lines.DistributionRule4 = rsInvRequest.Fields.Item("Det_CostingCode4").Value.ToString();
                    }

                    if (rsInvRequest.Fields.Item("Det_CostingCode5").Value.ToString() != "")
                    {
                        oInvTrans.Lines.DistributionRule5 = rsInvRequest.Fields.Item("Det_CostingCode5").Value.ToString();
                    }

                    oInvTrans.Lines.Add();

                    rsInvRequest.MoveNext();

                }



                if (oInvTrans.Add() != 0)
                {
                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Inventory Transfer | " + nErr.ToString() + "|" + errMsg);
                }


                string docEntry;
                docEntry = oCompany.GetNewObjectKey();

                string sql1 = "UPDATE T0 SET   "
                        + " T0.SapInventoryTransferId=" + docEntry + " "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();
                SapCompany.ExecuteQuery(oCompany, sql1);

            }

            return true;
        }

        /*
       * ---------------------------------------
       * add GoodsIssue
       * ---------------------------------------
       */
        public bool AddGoodsIssue(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsGoodsIssue = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsGoodsIssue = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapAddGoodsIssue] '" + Id.ToString() + "'");

            if (!rsGoodsIssue.EoF)
            {
                SAPbobsCOM.Documents oGoodsIssue = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
                if (rsGoodsIssue.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    string series = rsGoodsIssue.Fields.Item("Hdr_Series").Value.ToString();
                    string objectCode = rsGoodsIssue.Fields.Item("Hdr_ObjectCode").Value.ToString();
                    DateTime docDate = DateTime.Parse(rsGoodsIssue.Fields.Item("Hdr_DocDate").Value.ToString());
                    int rsSeries = int.Parse(SapCompany.RetRstField(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysGetSeries] '" + series + "','" + docDate + "','" + objectCode + "'"));
                    
                    if (rsSeries != 0)
                    {
                        oGoodsIssue.Series = rsSeries;
                    }
                }

                oGoodsIssue.DocDate = (DateTime)rsGoodsIssue.Fields.Item("Hdr_DocDate").Value; //Posting Date
                oGoodsIssue.TaxDate = (DateTime)rsGoodsIssue.Fields.Item("Hdr_TaxDate").Value; //Document Date
                oGoodsIssue.DocDueDate = (DateTime)rsGoodsIssue.Fields.Item("Hdr_DocDate").Value;

                oGoodsIssue.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsGoodsIssue.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oGoodsIssue.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsGoodsIssue.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oGoodsIssue.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsGoodsIssue.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();
                oGoodsIssue.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                while (!rsGoodsIssue.EoF)
                {


                    oGoodsIssue.Lines.ItemCode = rsGoodsIssue.Fields.Item("Det_ItemCode").Value.ToString();
                    if (rsGoodsIssue.Fields.Item("Det_ItemDescription").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.ItemDescription = rsGoodsIssue.Fields.Item("Det_ItemDescription").Value.ToString();
                    }

                    oGoodsIssue.Lines.Quantity = double.Parse(rsGoodsIssue.Fields.Item("Det_Quantity").Value.ToString());

                    if (rsGoodsIssue.Fields.Item("Det_WarehouseCode").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.WarehouseCode = rsGoodsIssue.Fields.Item("Det_WarehouseCode").Value.ToString();
                    }

                    if (rsGoodsIssue.Fields.Item("Det_AccountCode").Value.ToString() != "")
                    {
                        string CoaCode = rsGoodsIssue.Fields.Item("Det_AccountCode").Value.ToString();
                        //CoaCode = CoaCode.Replace("-", "");
                        //oGoodsIssue.Lines.AccountCode = SapCompany.RetRstField(oCompany, "SELECT T0.AcctCode FROM OACT T0   (NOLOCK)  WHERE T0.ActId='" + CoaCode + "'");
                        oGoodsIssue.Lines.AccountCode = CoaCode;
                    }

                    if (rsGoodsIssue.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.ProjectCode = rsGoodsIssue.Fields.Item("Det_ProjectCode").Value.ToString();
                    }

                    oGoodsIssue.Lines.UseBaseUnits = BoYesNoEnum.tNO;

                    oGoodsIssue.Lines.UoMEntry = int.Parse(rsGoodsIssue.Fields.Item("Det_UomEntry").Value.ToString());

                    if (rsGoodsIssue.Fields.Item("Det_CostingCode").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.CostingCode = rsGoodsIssue.Fields.Item("Det_CostingCode").Value.ToString();
                    }

                    if (rsGoodsIssue.Fields.Item("Det_CostingCode2").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.CostingCode2 = rsGoodsIssue.Fields.Item("Det_CostingCode2").Value.ToString();
                    }

                    if (rsGoodsIssue.Fields.Item("Det_CostingCode3").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.CostingCode3 = rsGoodsIssue.Fields.Item("Det_CostingCode3").Value.ToString();
                    }

                    if (rsGoodsIssue.Fields.Item("Det_CostingCode4").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.CostingCode4 = rsGoodsIssue.Fields.Item("Det_CostingCode4").Value.ToString();
                    }

                    if (rsGoodsIssue.Fields.Item("Det_CostingCode5").Value.ToString() != "")
                    {
                        oGoodsIssue.Lines.CostingCode5 = rsGoodsIssue.Fields.Item("Det_CostingCode5").Value.ToString();
                    }

                    String batchNumbers = rsGoodsIssue.Fields.Item("Det_BatchNumbers").Value;
                    if (batchNumbers != null || batchNumbers != "")
                    {
                        oGoodsIssue.Lines.BatchNumbers.SetCurrentLine(0);
                        oGoodsIssue.Lines.BatchNumbers.BatchNumber = batchNumbers;
                        oGoodsIssue.Lines.BatchNumbers.Quantity = double.Parse(rsGoodsIssue.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsGoodsIssue.Fields.Item("Det_BaseQtyUom").Value.ToString());
                        oGoodsIssue.Lines.BatchNumbers.Add();

                    }

                    oGoodsIssue.Lines.Add();

                    rsGoodsIssue.MoveNext();

                }


                if (oGoodsIssue.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Goods Issue | " + nErr.ToString() + "|" + errMsg);

                }

                string docEntry;
                docEntry = oCompany.GetNewObjectKey();
                string sql1; 

                sql1 = "UPDATE T0 SET   "
                        + " T0.SapGoodsIssueId=" + docEntry + " "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


            }

            return true;
        }

        /*
        * ---------------------------------------
        * add A/R Invoice
        * ---------------------------------------
        */
        public bool AddArInvoice(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsArInvoice = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            SAPbobsCOM.Recordset rsUom = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsArInvoice = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapAddArInvoice] '" + Id.ToString() + "'");

            if (!rsArInvoice.EoF)
            {
                SAPbobsCOM.Documents oArInvoice = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInvoices);
                if (rsArInvoice.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oArInvoice.Series = int.Parse(rsArInvoice.Fields.Item("Hdr_Series").Value.ToString());
                }
                oArInvoice.CardCode = rsArInvoice.Fields.Item("Hdr_CardCode").Value.ToString(); 

                oArInvoice.DocDate = (DateTime)rsArInvoice.Fields.Item("Hdr_DocDate").Value;
                oArInvoice.DocDueDate = (DateTime)rsArInvoice.Fields.Item("Hdr_DocDueDate").Value;

                oArInvoice.DocCurrency = rsArInvoice.Fields.Item("Hdr_DocCurrency").Value.ToString();
                oArInvoice.DocRate = double.Parse(rsArInvoice.Fields.Item("Hdr_DocRate").Value.ToString());


                if (rsArInvoice.Fields.Item("Hdr_PaymentGroupCode").Value.ToString() != "")
                {
                    oArInvoice.PaymentGroupCode = int.Parse(rsArInvoice.Fields.Item("Hdr_PaymentGroupCode").Value.ToString());
                }

                oArInvoice.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oArInvoice.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oArInvoice.NumAtCard = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oArInvoice.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString(); 

                oArInvoice.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                if (rsArInvoice.Fields.Item("Hdr_DocType").Value.ToString() == "I")
                {
                    oArInvoice.DocType = BoDocumentTypes.dDocument_Items;
                }
                else
                {
                    oArInvoice.DocType = BoDocumentTypes.dDocument_Service;
                } 


                while (!rsArInvoice.EoF)
                {

                    if (rsArInvoice.Fields.Item("Hdr_DocType").Value.ToString() == "I")
                    {
                        oArInvoice.Lines.ItemCode = rsArInvoice.Fields.Item("Det_ItemCode").Value.ToString();
                        if (rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString() != "")
                        {
                            oArInvoice.Lines.ItemDescription = rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString();
                        }

                        oArInvoice.Lines.Quantity = double.Parse(rsArInvoice.Fields.Item("Det_Quantity").Value.ToString());
                        if (rsArInvoice.Fields.Item("Det_WarehouseCode").Value.ToString() != "")
                        {
                            oArInvoice.Lines.WarehouseCode = rsArInvoice.Fields.Item("Det_WarehouseCode").Value.ToString();
                        }

                        oArInvoice.Lines.UnitPrice = double.Parse(rsArInvoice.Fields.Item("Det_UnitPrice").Value.ToString());

                        if (rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString() != "")
                        {
                            //rsUom = _Utils.SapCompany.GetRs(oCompany, "SELECT T0.UomEntry FROM OUOM T0 WHERE T0.UomCode = '" + rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString() + "'");

                            //oArInvoice.Lines.UoMEntry = int.Parse(rsUom.Fields.Item("UomEntry").Value.ToString());
                            
                            oArInvoice.Lines.UoMEntry = int.Parse(rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString());
                        }


                        String batchNumbers = rsArInvoice.Fields.Item("Det_BatchNumbers").Value;
                        if (batchNumbers != null || batchNumbers != "")
                        {
                            oArInvoice.Lines.BatchNumbers.SetCurrentLine(0);
                            oArInvoice.Lines.BatchNumbers.BatchNumber = batchNumbers;
                            oArInvoice.Lines.BatchNumbers.Quantity = double.Parse(rsArInvoice.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsArInvoice.Fields.Item("Det_BaseQtyUom").Value.ToString());
                            oArInvoice.Lines.BatchNumbers.Add();

                        }

                    }
                    else
                    {
                        oArInvoice.Lines.ItemDescription = rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_AccountCode").Value.ToString() != "")
                    {
                        string CoaCode = rsArInvoice.Fields.Item("Det_AccountCode").Value.ToString();
                        CoaCode = CoaCode.Replace("-", "");
                        oArInvoice.Lines.AccountCode = SapCompany.RetRstField(oCompany, "SELECT T0.AcctCode FROM OACT T0   (NOLOCK)  WHERE T0.ActId='" + CoaCode + "'");
                    }

                    if (rsArInvoice.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oArInvoice.Lines.ProjectCode = rsArInvoice.Fields.Item("Det_ProjectCode").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode").Value.ToString() != "")
                    {
                        oArInvoice.Lines.CostingCode = rsArInvoice.Fields.Item("Det_CostingCode").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode2").Value.ToString() != "")
                    {
                        oArInvoice.Lines.CostingCode2 = rsArInvoice.Fields.Item("Det_CostingCode2").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode3").Value.ToString() != "")
                    {
                        oArInvoice.Lines.CostingCode3 = rsArInvoice.Fields.Item("Det_CostingCode3").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode4").Value.ToString() != "")
                    {
                        oArInvoice.Lines.CostingCode4 = rsArInvoice.Fields.Item("Det_CostingCode4").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode5").Value.ToString() != "")
                    {
                        oArInvoice.Lines.CostingCode5 = rsArInvoice.Fields.Item("Det_CostingCode5").Value.ToString();
                    }

                    oArInvoice.Lines.TaxCode = rsArInvoice.Fields.Item("Det_TaxCode").Value.ToString();
                    oArInvoice.Lines.VatGroup = rsArInvoice.Fields.Item("Det_VatGroup").Value.ToString();

                    //oArInvoice.Lines.LineTotal = double.Parse(rsArInvoice.Fields.Item("Det_LineTotal").Value.ToString());

                    oArInvoice.Lines.Add();

                    rsArInvoice.MoveNext();

                }



                if (oArInvoice.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add A/R Invoice | " + nErr.ToString() + "|" + errMsg);

                }

                string docEntry;
                docEntry = oCompany.GetNewObjectKey();
                string sql1;
                

                sql1 = "UPDATE T0 SET   "
                        + " T0.SapArInvoiceId=" + docEntry + " "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


            }

            return true;
        }

        /*
        * ---------------------------------------
        * add Sales Order
        * ---------------------------------------
        */
        public bool AddSalesOrder(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsArInvoice = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            SAPbobsCOM.Recordset rsUom = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsArInvoice = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapAddSalesOrder] '" + Id.ToString() + "'");

            if (!rsArInvoice.EoF)
            {
                SAPbobsCOM.Documents oSalesOrder = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);
                if (rsArInvoice.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oSalesOrder.Series = int.Parse(rsArInvoice.Fields.Item("Hdr_Series").Value.ToString());
                }
                oSalesOrder.CardCode = rsArInvoice.Fields.Item("Hdr_CardCode").Value.ToString();

                oSalesOrder.DocDate = (DateTime)rsArInvoice.Fields.Item("Hdr_DocDate").Value;
                oSalesOrder.DocDueDate = (DateTime)rsArInvoice.Fields.Item("Hdr_DocDueDate").Value;

                oSalesOrder.DocCurrency = rsArInvoice.Fields.Item("Hdr_DocCurrency").Value.ToString();
                oSalesOrder.DocRate = double.Parse(rsArInvoice.Fields.Item("Hdr_DocRate").Value.ToString());


                if (rsArInvoice.Fields.Item("Hdr_PaymentGroupCode").Value.ToString() != "")
                {
                    oSalesOrder.PaymentGroupCode = int.Parse(rsArInvoice.Fields.Item("Hdr_PaymentGroupCode").Value.ToString());
                }

                oSalesOrder.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oSalesOrder.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oSalesOrder.NumAtCard = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oSalesOrder.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsArInvoice.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();

                oSalesOrder.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                if (rsArInvoice.Fields.Item("Hdr_DocType").Value.ToString() == "I")
                {
                    oSalesOrder.DocType = BoDocumentTypes.dDocument_Items;
                }
                else
                {
                    oSalesOrder.DocType = BoDocumentTypes.dDocument_Service;
                }


                while (!rsArInvoice.EoF)
                {

                    if (rsArInvoice.Fields.Item("Hdr_DocType").Value.ToString() == "I")
                    {
                        oSalesOrder.Lines.ItemCode = rsArInvoice.Fields.Item("Det_ItemCode").Value.ToString();
                        if (rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString() != "")
                        {
                            oSalesOrder.Lines.ItemDescription = rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString();
                        }

                        oSalesOrder.Lines.Quantity = double.Parse(rsArInvoice.Fields.Item("Det_Quantity").Value.ToString());
                        if (rsArInvoice.Fields.Item("Det_WarehouseCode").Value.ToString() != "")
                        {
                            oSalesOrder.Lines.WarehouseCode = rsArInvoice.Fields.Item("Det_WarehouseCode").Value.ToString();
                        }

                        oSalesOrder.Lines.UnitPrice = double.Parse(rsArInvoice.Fields.Item("Det_UnitPrice").Value.ToString());

                        if (rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString() != "")
                        {
                            //rsUom = _Utils.SapCompany.GetRs(oCompany, "SELECT T0.UomEntry FROM OUOM T0 WHERE T0.UomCode = '" + rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString() + "'");

                            //oSalesOrder.Lines.UoMEntry = int.Parse(rsUom.Fields.Item("UomEntry").Value.ToString());

                            oSalesOrder.Lines.UoMEntry = int.Parse(rsArInvoice.Fields.Item("Det_UoMEntry").Value.ToString());
                        }


                        String batchNumbers = rsArInvoice.Fields.Item("Det_BatchNumbers").Value;
                        if (batchNumbers != null || batchNumbers != "")
                        {
                            oSalesOrder.Lines.BatchNumbers.SetCurrentLine(0);
                            oSalesOrder.Lines.BatchNumbers.BatchNumber = batchNumbers;
                            oSalesOrder.Lines.BatchNumbers.Quantity = double.Parse(rsArInvoice.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsArInvoice.Fields.Item("Det_BaseQtyUom").Value.ToString());
                            oSalesOrder.Lines.BatchNumbers.Add();

                        }

                    }
                    else
                    {
                        oSalesOrder.Lines.ItemDescription = rsArInvoice.Fields.Item("Det_ItemDescription").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_AccountCode").Value.ToString() != "")
                    {
                        string CoaCode = rsArInvoice.Fields.Item("Det_AccountCode").Value.ToString();
                        CoaCode = CoaCode.Replace("-", "");
                        oSalesOrder.Lines.AccountCode = SapCompany.RetRstField(oCompany, "SELECT T0.AcctCode FROM OACT T0   (NOLOCK)  WHERE T0.ActId='" + CoaCode + "'");
                    }

                    if (rsArInvoice.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.ProjectCode = rsArInvoice.Fields.Item("Det_ProjectCode").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.CostingCode = rsArInvoice.Fields.Item("Det_CostingCode").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode2").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.CostingCode2 = rsArInvoice.Fields.Item("Det_CostingCode2").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode3").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.CostingCode3 = rsArInvoice.Fields.Item("Det_CostingCode3").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode4").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.CostingCode4 = rsArInvoice.Fields.Item("Det_CostingCode4").Value.ToString();
                    }

                    if (rsArInvoice.Fields.Item("Det_CostingCode5").Value.ToString() != "")
                    {
                        oSalesOrder.Lines.CostingCode5 = rsArInvoice.Fields.Item("Det_CostingCode5").Value.ToString();
                    }

                    oSalesOrder.Lines.TaxCode = rsArInvoice.Fields.Item("Det_TaxCode").Value.ToString();
                    oSalesOrder.Lines.VatGroup = rsArInvoice.Fields.Item("Det_VatGroup").Value.ToString();

                    //oSalesOrder.Lines.LineTotal = double.Parse(rsArInvoice.Fields.Item("Det_LineTotal").Value.ToString());

                    oSalesOrder.Lines.Add();

                    rsArInvoice.MoveNext();

                }

                if (oSalesOrder.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Sales Order | " + nErr.ToString() + "|" + errMsg);

                }

                string docEntry;
                docEntry = oCompany.GetNewObjectKey();
                string sql1;


                sql1 = "UPDATE T0 SET   "
                        + " T0.SapSalesOrderId=" + docEntry + " "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_SettlementInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


            }

            return true;
        }


        /*
        * ---------------------------------------
        *  Cancel Inventory Transfer
        * ---------------------------------------
        */
        public bool CancelInventoryTransfer(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;

            SAPbobsCOM.Recordset rsInvTrans = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsInvTrans = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].[dbo].[SpSettlementInventory_SapCancelInventoryTransfer] '" + Id.ToString() + "'");

            if (!rsInvTrans.EoF)
            {
                SAPbobsCOM.StockTransfer oInvTrans = (SAPbobsCOM.StockTransfer)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oStockTransfer);

                oInvTrans.GetByKey(int.Parse(rsInvTrans.Fields.Item("Hdr_DocEntry").Value.ToString()));

                if (oInvTrans.Cancel() != 0)
                {
                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();

                    SapCompany.CleanUp(rsInvTrans);

                    throw new Exception("[VALIDATION] - Cancel Inventory Transfer - " + nErr.ToString() + "|" + errMsg);
                }
                SapCompany.CleanUp(oInvTrans);

                //SAPbobsCOM.Documents oCancelDoc = oInvTrans.CreateCancellationDocument();
                //if (rsInvTrans.Fields.Item("Hdr_Series").Value.ToString() != "")
                //{
                //    oCancelDoc.Series = int.Parse(rsInvTrans.Fields.Item("Hdr_Series").Value.ToString());
                //}
                //oCancelDoc.DocDate = (DateTime)rsInvTrans.Fields.Item("Hdr_DocDate").Value;


                //if (oCancelDoc.Add() != 0)
                //{
                //    nErr = oCompany.GetLastErrorCode();
                //    errMsg = oCompany.GetLastErrorDescription();

                //    SapCompany.CleanUp(rsInvTrans);
                //    SapCompany.CleanUp(oCancelDoc);

                //    throw new Exception("[VALIDATION] - Cancel Inventory Transfer - " + nErr.ToString() + "|" + errMsg);
                //}
                //SapCompany.CleanUp(oCancelDoc);
            }

            return true;
        }

        /*
        * ---------------------------------------
        *  Cancel Goods Issue 
        * ---------------------------------------
        */
        public bool CancelGoodsIssue(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsGoodsReceipt = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsGoodsReceipt = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapCancelGoodsIssue] '" + Id.ToString() + "'");

            if (!rsGoodsReceipt.EoF)
            {
                SAPbobsCOM.Documents oGoodsReceipt = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                if (rsGoodsReceipt.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oGoodsReceipt.Series = int.Parse(rsGoodsReceipt.Fields.Item("Hdr_Series").Value.ToString());
                }

                oGoodsReceipt.DocDate = (DateTime)rsGoodsReceipt.Fields.Item("Hdr_DocDate").Value; //Posting Date
                oGoodsReceipt.TaxDate = (DateTime)rsGoodsReceipt.Fields.Item("Hdr_TaxDate").Value; //Document Date


                oGoodsReceipt.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsGoodsReceipt.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
                oGoodsReceipt.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsGoodsReceipt.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
                oGoodsReceipt.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsGoodsReceipt.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString(); 
                oGoodsReceipt.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

                while (!rsGoodsReceipt.EoF)
                {


                    oGoodsReceipt.Lines.ItemCode = rsGoodsReceipt.Fields.Item("Det_ItemCode").Value.ToString();
                    if (rsGoodsReceipt.Fields.Item("Det_ItemDescription").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.ItemDescription = rsGoodsReceipt.Fields.Item("Det_ItemDescription").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_WarehouseCode").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.WarehouseCode = rsGoodsReceipt.Fields.Item("Det_WarehouseCode").Value.ToString();
                    }

                    oGoodsReceipt.Lines.Quantity = double.Parse(rsGoodsReceipt.Fields.Item("Det_Quantity").Value.ToString());
                    oGoodsReceipt.Lines.UnitPrice = double.Parse(rsGoodsReceipt.Fields.Item("Det_UnitPrice").Value.ToString());

                    oGoodsReceipt.Lines.UseBaseUnits = BoYesNoEnum.tNO;

                    oGoodsReceipt.Lines.UoMEntry = int.Parse(rsGoodsReceipt.Fields.Item("Det_UomEntry").Value.ToString());

                    if (rsGoodsReceipt.Fields.Item("Det_AccountCode").Value.ToString() != "")
                    {
                        string CoaCode = rsGoodsReceipt.Fields.Item("Det_AccountCode").Value.ToString();
                        //CoaCode = CoaCode.Replace("-", "");
                        //oGoodsReceipt.Lines.AccountCode = SapCompany.RetRstField(oCompany, "SELECT T0.AcctCode FROM OACT T0   (NOLOCK)  WHERE T0.ActId='" + CoaCode + "'");
                        oGoodsReceipt.Lines.AccountCode = CoaCode;
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_ProjectCode").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.ProjectCode = rsGoodsReceipt.Fields.Item("Det_ProjectCode").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_CostingCode").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.CostingCode = rsGoodsReceipt.Fields.Item("Det_CostingCode").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_CostingCode2").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.CostingCode2 = rsGoodsReceipt.Fields.Item("Det_CostingCode2").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_CostingCode3").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.CostingCode3 = rsGoodsReceipt.Fields.Item("Det_CostingCode3").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_CostingCode4").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.CostingCode4 = rsGoodsReceipt.Fields.Item("Det_CostingCode4").Value.ToString();
                    }

                    if (rsGoodsReceipt.Fields.Item("Det_CostingCode5").Value.ToString() != "")
                    {
                        oGoodsReceipt.Lines.CostingCode5 = rsGoodsReceipt.Fields.Item("Det_CostingCode5").Value.ToString();
                    }

                    String batchNumbers = rsGoodsReceipt.Fields.Item("Det_BatchNumbers").Value;
                    if (batchNumbers != null || batchNumbers != "")
                    {
                        oGoodsReceipt.Lines.BatchNumbers.SetCurrentLine(0);
                        oGoodsReceipt.Lines.BatchNumbers.BatchNumber = batchNumbers;
                        oGoodsReceipt.Lines.BatchNumbers.Quantity = double.Parse(rsGoodsReceipt.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsGoodsReceipt.Fields.Item("Det_BaseQtyUom").Value.ToString());
                        oGoodsReceipt.Lines.BatchNumbers.Add();

                    }

                    oGoodsReceipt.Lines.Add();

                    rsGoodsReceipt.MoveNext();

                }


                if (oGoodsReceipt.Add() != 0)
                {

                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Add Goods Receipt | " + nErr.ToString() + "|" + errMsg);

                } 

            }

            return true;
        }

        public bool CancelSalesOrder(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsSalesOrder = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsSalesOrder = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapCancelSalesOrder] '" + Id.ToString() + "'");

            if (!rsSalesOrder.EoF)
            {
                SAPbobsCOM.Documents oSalesOrder = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders);

                oSalesOrder.GetByKey(int.Parse(rsSalesOrder.Fields.Item("Hdr_DocEntry").Value.ToString()));

                //SAPbobsCOM.Documents oCancelDoc = oSalesOrder.CreateCancellationDocument();

                if (oSalesOrder.Cancel() != 0)
                {
                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Cancel Sales Order - " + nErr.ToString() + "|" + errMsg);
                }



            }



            return true;
        }

        public bool CancelArInvoice(SAPbobsCOM.Company oCompany, int userId, long Id)
        {
            int nErr;
            string errMsg;


            SAPbobsCOM.Recordset rsArInvoice = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            rsArInvoice = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSettlementInventory_SapCancelArInvoice] '" + Id.ToString() + "'");

            if (!rsArInvoice.EoF)
            {
                SAPbobsCOM.Documents oArInvoice = (SAPbobsCOM.Documents)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInvoices);

                oArInvoice.GetByKey(int.Parse(rsArInvoice.Fields.Item("Hdr_DocEntry").Value.ToString()));

                SAPbobsCOM.Documents oCancelDoc = oArInvoice.CreateCancellationDocument();
                if (rsArInvoice.Fields.Item("Hdr_Series").Value.ToString() != "")
                {
                    oCancelDoc.Series = int.Parse(rsArInvoice.Fields.Item("Hdr_Series").Value.ToString());
                }
                oCancelDoc.DocDate = (DateTime)rsArInvoice.Fields.Item("Hdr_DocDate").Value;


                if (oCancelDoc.Add() != 0)
                {
                    nErr = oCompany.GetLastErrorCode();
                    errMsg = oCompany.GetLastErrorDescription();
                    throw new Exception("[VALIDATION] - Cancel A/R invoice - " + nErr.ToString() + "|" + errMsg);
                }



            }



            return true;
        }

        public SettlementInventoryModel GetNewModel(int userId)
        {
            SettlementInventoryModel model = new SettlementInventoryModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft"; 
            return model;
        } 


        public SettlementInventoryModel GetById(int userId, long id = 0)
        {
            SettlementInventoryModel model = null;
            if (id != 0)
            {
                Tx_SettlementInventory tx_SettlementInventory;
                tx_SettlementInventory = DbProvider.dbApp.SingleOrDefault<Tx_SettlementInventory>((Object)id);

                if (tx_SettlementInventory != null)
                {
                    model = new SettlementInventoryModel();
                    CopyProperty.CopyProperties(tx_SettlementInventory, model, false);

                    model.ListInventory_ = this.GetSettlementInventory_Inventory(id);
                    model.ListActivity_ = GetSettlementInventory_Activity(id);
                    model.ListAttachments_ = this.GetSettlementRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<SettlementRequest_AttachmentModel> GetSettlementRequest_Attachments(long id = 0)
        {
            var requestService = new SettlementRequestService();
            var tx_model = DbProvider.dbApp.SingleOrDefault<Tx_SettlementInventory>((object)id);
            long requestId = (long)tx_model.SettlementRequestId;

            return requestService.GetSettlementRequest_Attachments(requestId);
        }

        public List<SettlementInventory_InventoryModel> GetSettlementInventory_Inventory(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementInventory_Inventory T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementInventory_InventoryModel>(sql);
        }
        
        public List<SettlementInventory_ActivityModel> GetSettlementInventory_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementInventory_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementInventory_ActivityModel>(sql);
        }

//        public SettlementInventoryModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
//        {
//            SettlementInventoryModel model = null;
//            if (CopyFromForm == "AdvanceInventory")
//            {
//                if (CopyFromId != 0)
//                {
//                    string ssql;
//                    ssql = @"SELECT  TOP 1 T0.AdvanceRequestId, T0.AdvanceRequestTransNo, T0.Id AS AdvanceInventoryId, T0.ProjectCode, T0.TransNo AS AdvanceInventoryTransNo, 
//                                T0.[TransDate] , 
//                                'Draft' AS [Status]  
//                            FROM Tx_AdvanceInventory T0    
//                            WHERE T0.Id=@0";

//                    model = DbProvider.dbApp.SingleOrDefault<SettlementInventoryModel>(ssql, CopyFromId);
//                    model.TransDate = DateTime.Now.Date;

//                    ssql = "SELECT T0.*, T0.Qty AS BaseQty FROM Tx_AdvanceInventory_Inventory T0   WHERE T0.Id=@0  ";
//                    model.ListInventory_ = DbProvider.dbApp.Fetch<SettlementInventory_InventoryModel>(ssql, CopyFromId);
//                }

//            }
//            return model;
//        }

        public SettlementInventoryModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            SettlementInventoryModel model = null;
            if (CopyFromForm == "SettlementRequest")
            {
                if (CopyFromId != 0)
                {
                    string ssql;
                    ssql = @"SELECT  TOP 1  T0.Id AS SettlementRequestId, T1.Id AS AdvanceRequestId, T2.Id AS AdvanceInventoryId,
                                T0.TransNo AS SettlementRequestTransNo, T1.TransNo AS AdvanceRequestTransNo, T2.TransNo AS AdvanceInventoryTransNo,    
                                T1.InventoryType , T1.DepartmentCode , T0.Outlet ,
                                T0.[TransDate] , T0.BpCode , T0.BpName, T0.InTransitWhsCode, T0.Remark, 
                                'Draft' AS [Status]  
                            FROM Tx_SettlementRequest T0
                            INNER JOIN Tx_AdvanceRequest T1 ON T1.Id = T0.AdvanceRequestId
                            INNER JOIN Tx_AdvanceInventory T2 ON T2.AdvanceRequestId = T1.Id AND T2.IsAfterPosted = 'Y' AND T2.Status = 'Posted'
                            WHERE T0.Id=@0 AND T0.Status = 'Posted' ";
                    model = DbProvider.dbApp.SingleOrDefault<SettlementInventoryModel>(ssql, CopyFromId);
                       
                    if (model != null)
                    {
                        model.TransDate = DateTime.Now.Date;

                        ssql = "SELECT T0.*, T0.Qty AS BaseQty, T0.Qty AS QtyOut FROM Tx_SettlementRequest_Inventory T0   WHERE T0.Id=@0   ";
                        model.ListInventory_ = DbProvider.dbApp.Fetch<SettlementInventory_InventoryModel>(ssql, CopyFromId);
                        
                        ssql = "SELECT T0.*  FROM Tx_SettlementRequest_Activity T0   WHERE T0.Id=@0   ";
                        model.ListActivity_ = DbProvider.dbApp.Fetch<SettlementInventory_ActivityModel>(ssql, CopyFromId);

                        ssql = "SELECT T0.* FROM Tx_SettlementRequest_Attachment T0   WHERE T0.Id=@0  ";
                        model.ListAttachments_ = DbProvider.dbApp.Fetch<SettlementRequest_AttachmentModel>(ssql, CopyFromId);
                    }
                }

            }
            return model;
        }

        public SettlementInventoryModel NavFirst(int userId)
        {
            SettlementInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_SettlementInventory T0   WHERE T0.TransType = 'SettlementInventory' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public SettlementInventoryModel NavPrevious(int userId, long id = 0)
        {
            SettlementInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementInventory T0   WHERE T0.TransType = 'SettlementInventory' AND T0.Id<@Id ",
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

        public SettlementInventoryModel NavNext(int userId, long id = 0)
        {
            SettlementInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_SettlementInventory T0   WHERE T0.TransType = 'SettlementInventory' AND T0.Id>@Id ",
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

        public SettlementInventoryModel NavLast(int userId)
        {
            SettlementInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementInventory T0   WHERE T0.TransType = 'SettlementInventory' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }


        public long Detail_Add(SettlementInventory_InventoryModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementInventory_Inventory tx_SettlementInventory_Inventory = new Tx_SettlementInventory_Inventory();

                    CopyProperty.CopyProperties(model, tx_SettlementInventory_Inventory, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementInventory_Inventory.Id = Id;
                    tx_SettlementInventory_Inventory.CreatedDate = dtModified;
                    tx_SettlementInventory_Inventory.CreatedUser = UserId;
                    tx_SettlementInventory_Inventory.ModifiedDate = dtModified;
                    tx_SettlementInventory_Inventory.ModifiedUser = UserId;

                    
                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementInventory_Inventory); 
                    scope.Complete();
                }
            }

            return DetId;

        }


        public void Detail_Update(SettlementInventory_InventoryModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementInventory_Inventory tx_SettlementInventory_Inventory = DbProvider.dbApp.SingleOrDefault<Tx_SettlementInventory_Inventory>((Object)model.DetId);

                    if (tx_SettlementInventory_Inventory != null)
                    {


                        tx_SettlementInventory_Inventory.QtyIn = model.QtyIn;
                        tx_SettlementInventory_Inventory.WhsCodeIn = model.WhsCodeIn;
                        tx_SettlementInventory_Inventory.QtyOut = model.QtyOut;
                        //tx_SettlementInventory_Inventory.QtyInvoice = model.QtyInvoice;
                        tx_SettlementInventory_Inventory.SoQty = model.SoQty;
                        tx_SettlementInventory_Inventory.Description = model.Description;

                        //if (model.QtyInvoice == 0 || model.QtyInvoice == null)
                        //{
                        //    tx_SettlementInventory_Inventory.LineTotalTc = 0;
                        //}
                        if (model.SoQty == 0 || model.SoQty == null)
                        {
                            tx_SettlementInventory_Inventory.LineTotalTc = 0;
                        }
                        else 
                        {
                            tx_SettlementInventory_Inventory.LineTotalTc = model.SoQty * model.UnitPriceTc;
                        }

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementInventory_Inventory.ModifiedDate = dtModified;
                        tx_SettlementInventory_Inventory.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementInventory_Inventory, tx_SettlementInventory_Inventory.getModifiedColumns().Keys);

                       
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementInventory_InventoryModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementInventory_Inventory>((Object)model.DetId);

                         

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


        //Detail Activity
        public long Activity_Add(SettlementInventory_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementInventory_Activity tx_SettlementInventory_Activity = new Tx_SettlementInventory_Activity();

                    CopyProperty.CopyProperties(model, tx_SettlementInventory_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementInventory_Activity.Id = Id;
                    tx_SettlementInventory_Activity.CreatedDate = dtModified;
                    tx_SettlementInventory_Activity.CreatedUser = UserId;
                    tx_SettlementInventory_Activity.ModifiedDate = dtModified;
                    tx_SettlementInventory_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementInventory_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Activity_Update(SettlementInventory_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementInventory_Activity tx_SettlementInventory_Activity = DbProvider.dbApp.SingleOrDefault<Tx_SettlementInventory_Activity>((Object)model.DetId);

                    if (tx_SettlementInventory_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_SettlementInventory_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementInventory_Activity.ModifiedDate = dtModified;
                        tx_SettlementInventory_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementInventory_Activity, tx_SettlementInventory_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Activity_Delete(SettlementInventory_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementInventory_Activity>((Object)model.DetId);

                        scope.Complete();
                    }

                }
            }
        }


    }

    #endregion

}