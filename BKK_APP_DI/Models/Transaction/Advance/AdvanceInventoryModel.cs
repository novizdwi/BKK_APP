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
using Models.Transaction.SettlementInventory;

namespace Models.Transaction.AdvanceInventory
{

    #region Models


    public class AdvanceInventoryModel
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
        public string InventoryType { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        //[Required(ErrorMessage = "required")]
        public string Outlet { get; set; }
        public string BpCode { get; set; }
        public string BpName { get; set; }
        public string InTransitWhsCode { get; set; }
        public string Remark { get; set; }

        //public string ProjectNo { get; set; }

        //public string ProjectCode { get; set; }

        public List<AdvanceInventory_InventoryModel> ListInventory_ = new List<AdvanceInventory_InventoryModel>();
        public AdvanceInventory_Inventorys DetailInventorys_ { get; set; }

        public List<AdvanceInventory_ActivityModel> ListActivity_ = new List<AdvanceInventory_ActivityModel>();
        public AdvanceInventory_Activities DetailActivities_ { get; set; }

        public List<AdvanceRequest_AttachmentModel> ListAttachments_ = new List<AdvanceRequest_AttachmentModel>();
    }

    public class AdvanceInventory_Activities
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceInventory_ActivityModel> insertedRowValues { get; set; }
        public List<AdvanceInventory_ActivityModel> modifiedRowValues { get; set; }
    }

    public class AdvanceInventory_ActivityModel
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



    public class AdvanceInventory_InventoryModel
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

        //[Required(ErrorMessage = "required")]
        public decimal? BaseQty { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? Qty { get; set; }

        public decimal? UnitPriceTc { get; set; }

        public decimal? LineTotalTc { get; set; }

        public string SalUnitMsr { get; set; }
        public int UomEntry { get; set; }
        public decimal BaseQtyUom { get; set; }

        public string DistNumber { get; set; }

        //[Required(ErrorMessage = "required")]
        public string WhsCode { get; set; }


        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class AdvanceInventory_Inventorys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceInventory_InventoryModel> insertedRowValues { get; set; }
        public List<AdvanceInventory_InventoryModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class AdvanceInventoryService
    {

        public long Add(AdvanceInventoryModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_AdvanceInventory tx_AdvanceInventory = new Tx_AdvanceInventory();

                    CopyProperty.CopyProperties(model, tx_AdvanceInventory, false);

                    tx_AdvanceInventory.TransType = "AdvanceInventory";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "AdvanceInventory",
                         Date = model.TransDate
                     }
                   );
                    tx_AdvanceInventory.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_AdvanceInventory.CreatedDate = dtModified;
                    tx_AdvanceInventory.CreatedUser = model._UserId;
                    tx_AdvanceInventory.ModifiedDate = dtModified;
                    tx_AdvanceInventory.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_AdvanceInventory);
                    keyValue = Id.ToString();

                    if (tx_AdvanceInventory.AdvanceRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpAdvanceInventory_CopyFromAdvanceRequest] @Id   ",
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

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceInventory), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceInventory", "after", typeof(Tx_AdvanceInventory), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(AdvanceInventoryModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_AdvanceInventory), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceInventory", "before", typeof(Tx_AdvanceInventory), "update", keyValue);


                    Tx_AdvanceInventory tx_AdvanceInventory = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceInventory>((Object)model.Id);

                    if (tx_AdvanceInventory != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType","IsReadySettlement" };
                        CopyProperty.CopyProperties(model, tx_AdvanceInventory, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceInventory.ModifiedDate = dtModified;
                        tx_AdvanceInventory.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_AdvanceInventory, tx_AdvanceInventory.getModifiedColumns().Keys);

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
                                    AdvanceInventory_InventoryModel item = new AdvanceInventory_InventoryModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if (model.DetailActivities_ != null)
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
                                    AdvanceInventory_ActivityModel item = new AdvanceInventory_ActivityModel();
                                    item.DetId = activity;
                                    Activity_Delete(item);
                                }
                            }
                        }


                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_AdvanceInventory), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceInventory", "after", typeof(Tx_AdvanceInventory), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        } 

        public void Post(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();
            AdvanceInventoryModel model = GetById(userId, Id);

            //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceInventory), "post", keyValue);

            SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            try
            {
                oCompany = SAPCachedCompany.GetCompany();

                oCompany.StartTransaction();

                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceInventory", "before", typeof(Tx_AdvanceInventory), "post", keyValue);

                //##LockMantap:Tx_AdvanceInventory
                //-------------------------------
                string sqlLockRow = @"
                                   SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceInventory T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceInventory_Inventory T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_AdvanceInventory_Inventory T0_ WHERE T0_.Id={0})   ;
                                    SELECT 1 AS Idu                                        
                                    ";
                sqlLockRow = string.Format(sqlLockRow, keyValue, DbProvider.dbApp_Name);
                //DbProvider.dbApp.Execute(sqlLockRow);
                SapCompany.ExecuteQuery(oCompany, sqlLockRow);
                //-------------------------------

                AddInventoryTransfer(oCompany, userId, Id);

                var sql1 = "UPDATE T0 SET   "
                    + " T0.Status='Posted',"
                    + " T0.IsAfterPosted ='Y',"
                    + " T0.ModifiedUser=" + userId.ToString() + ","
                    + " T0.ModifiedDate=GETDATE() "
                    + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceInventory T0 "
                    + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceInventory), "post", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceInventory", "after", typeof(Tx_AdvanceInventory), "post", keyValue);

                //------------------
                //Approval
                //-----------------
                //proses comit ada di dalam procedure ya
                var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_AdvanceInventory", keyValue);
                Approval.ApprovalProcedure(oCompany, userId, "AdvanceInventory", "Tx_AdvanceInventory", keyValue, deptCode);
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

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_AdvanceInventory), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceInventory", "before", typeof(Tx_AdvanceInventory), "cancel", keyValue);


                CancelInventoryTransfer(oCompany, userId, Id);

                var sql1 = "UPDATE T0 SET   "
                        + " T0.Status='Cancel'," 
                        + " T0.ModifiedUser=" + userId.ToString() + ","
                        + " T0.ModifiedDate=GETDATE() "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceInventory T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_AdvanceInventory), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceInventory", "after", typeof(Tx_AdvanceInventory), "cancel", keyValue);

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

            rsInvRequest = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceInventory_SapAddInventoryTransfer] '" + Id.ToString() + "'");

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
                oInvTrans.CardCode= rsInvRequest.Fields.Item("Hdr_CardCode").Value.ToString();
                oInvTrans.ShipToCode= rsInvRequest.Fields.Item("Hdr_ShipTo").Value.ToString();
                oInvTrans.ContactPerson = int.Parse(rsInvRequest.Fields.Item("Hdr_ContactPerson").Value.ToString());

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
                    if (!string.IsNullOrEmpty(batchNumbers))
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
                    throw new Exception("[VALIDATION] - Add Inventory Transfer | " + nErr.ToString() + " | " + errMsg);
                }


                string docEntry;
                docEntry = oCompany.GetNewObjectKey();  

                string sql1 = "UPDATE T0 SET   "
                        + " T0.SapInventoryTransferId=" + docEntry + " "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceInventory T0 "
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

            rsInvTrans = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].[dbo].[SpAdvanceInventory_SapCancelInventoryTransfer] '" + Id.ToString() + "'");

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
        //public bool CancelInventoryTransfer(SAPbobsCOM.Company oCompany, int userId, long Id)
        //{
        //    int nErr;
        //    string errMsg;


        //    SAPbobsCOM.Recordset rsInvRequest = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

        //    rsInvRequest = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceInventory_SapCancelInventoryTransfer] '" + Id.ToString() + "'");

        //    if (!rsInvRequest.EoF)
        //    {
        //        SAPbobsCOM.StockTransfer oInvTrans = (SAPbobsCOM.StockTransfer)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oStockTransfer);
        //        if (rsInvRequest.Fields.Item("Hdr_Series").Value.ToString() != "")
        //        {
        //            oInvTrans.Series = int.Parse(rsInvRequest.Fields.Item("Hdr_Series").Value.ToString());
        //        }

        //        oInvTrans.DocDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDate").Value;
        //        oInvTrans.DueDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDueDate").Value;
        //        oInvTrans.TaxDate = (DateTime)rsInvRequest.Fields.Item("Hdr_DocDate").Value;
        //        oInvTrans.SalesPersonCode = int.Parse(rsInvRequest.Fields.Item("Hdr_SalesPersonCode").Value.ToString());
        //        oInvTrans.Comments = rsInvRequest.Fields.Item("Hdr_Comments").Value.ToString();
        //        oInvTrans.FromWarehouse = rsInvRequest.Fields.Item("Hdr_FromWarehouseCode").Value.ToString();
        //        oInvTrans.ToWarehouse = rsInvRequest.Fields.Item("Hdr_ToWarehouseCode").Value.ToString();
        //        oInvTrans.Address = rsInvRequest.Fields.Item("Hdr_Address").Value.ToString();


        //        oInvTrans.UserFields.Fields.Item("U_IDU_WebTransType").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransType").Value.ToString();
        //        oInvTrans.UserFields.Fields.Item("U_IDU_WebTransNo").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransNo").Value.ToString();
        //        oInvTrans.UserFields.Fields.Item("U_IDU_WebTransId").Value = rsInvRequest.Fields.Item("Hdr_U_IDU_WebTransId").Value.ToString();
        //        oInvTrans.UserFields.Fields.Item("U_IDU_WebUserId").Value = userId.ToString();

        //        while (!rsInvRequest.EoF)
        //        {

        //            oInvTrans.Lines.ItemCode = rsInvRequest.Fields.Item("Det_ItemCode").Value.ToString();

        //            oInvTrans.Lines.Quantity = double.Parse(rsInvRequest.Fields.Item("Det_Quantity").Value.ToString());

        //            oInvTrans.Lines.FromWarehouseCode = rsInvRequest.Fields.Item("Det_FromWarehouseCode").Value.ToString();

        //            oInvTrans.Lines.WarehouseCode = rsInvRequest.Fields.Item("Det_WarehouseCode").Value.ToString();

        //            oInvTrans.Lines.UseBaseUnits = BoYesNoEnum.tNO;

        //            oInvTrans.Lines.UoMEntry = int.Parse(rsInvRequest.Fields.Item("Det_UomEntry").Value.ToString());

        //            String batchNumbers = rsInvRequest.Fields.Item("Det_BatchNumbers").Value;
        //            if (batchNumbers != null || batchNumbers != "")
        //            {
        //                oInvTrans.Lines.BatchNumbers.SetCurrentLine(0);
        //                oInvTrans.Lines.BatchNumbers.BatchNumber = batchNumbers;
        //                oInvTrans.Lines.BatchNumbers.Quantity = double.Parse(rsInvRequest.Fields.Item("Det_Quantity").Value.ToString()) * double.Parse(rsInvRequest.Fields.Item("Det_BaseQtyUom").Value.ToString());
        //                oInvTrans.Lines.BatchNumbers.Add();

        //            }

        //            oInvTrans.Lines.Add();

        //            rsInvRequest.MoveNext();

        //        }



        //        if (oInvTrans.Add() != 0)
        //        {
        //            nErr = oCompany.GetLastErrorCode();
        //            errMsg = oCompany.GetLastErrorDescription();
        //            throw new Exception("[VALIDATION] - Add Inventory Transfer - Cancel | " + nErr.ToString() + "|" + errMsg);
        //        }




        //    }

        //    return true;
        //}



        public AdvanceInventoryModel GetNewModel(int userId)
        {
            AdvanceInventoryModel model = new AdvanceInventoryModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft"; 
            return model;
        } 


        public AdvanceInventoryModel GetById(int userId, long id = 0)
        {
            AdvanceInventoryModel model = null;
            if (id != 0)
            {
                //Tx_AdvanceInventory tx_AdvanceInventory;
                //tx_AdvanceInventory = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceInventory>((Object)id);

                var sql = PetaPoco.Sql.Builder
                    .Append("SELECT T0.* FROM Tx_AdvanceInventory T0 WHERE T0.Id=@Id ",
                    new
                    {
                        Id = id
                    }
                  );

                model = DbProvider.dbApp.Single<AdvanceInventoryModel>(sql);


                if (model != null)
                {
                    //model = new AdvanceInventoryModel();
                    //CopyProperty.CopyProperties(tx_AdvanceInventory, model, false);

                    model.ListInventory_ = this.GetAdvanceInventory_Inventory(id);
                    model.ListActivity_ = GetAdvanceInventory_Activity(id);
                    model.ListAttachments_ = this.GetAdvanceRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<AdvanceRequest_AttachmentModel> GetAdvanceRequest_Attachments(long id = 0)
        {
            var requestService = new AdvanceRequestService();
            var tx_model = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceInventory>((object)id);
            long requestId = (long)tx_model.AdvanceRequestId;

            return requestService.GetAdvanceRequest_Attachments(requestId);
        }

        public List<AdvanceInventory_InventoryModel> GetAdvanceInventory_Inventory(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceInventory_Inventory T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceInventory_InventoryModel>(sql);
        }
        public List<AdvanceInventory_ActivityModel> GetAdvanceInventory_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceInventory_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceInventory_ActivityModel>(sql);
        }

        public AdvanceInventoryModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            AdvanceInventoryModel model = null;
            if (CopyFromForm == "AdvanceRequest")
            {
                if (CopyFromId != 0)
                {
                    string ssql;
                    ssql = @"SELECT  TOP 1  T0.Id AS AdvanceRequestId, T0.ProjectNo, T0.ProjectCode, T0.TransNo AS AdvanceRequestTransNo, 
                                T0.[TransDate] , T0.BpCode, T0.BpName, T0.InTransitWhsCode, T0.InventoryType, T0.DepartmentCode , T0.Outlet , 
                                T0.Remark,
                                'Draft' AS [Status]  
                            FROM Tx_AdvanceRequest T0    
                            WHERE T0.Id=@0";

                    model = DbProvider.dbApp.SingleOrDefault<AdvanceInventoryModel>(ssql, CopyFromId);
                    model.TransDate = DateTime.Now.Date;

                    ssql = "SELECT T0.*, T0.Qty AS BaseQty FROM Tx_AdvanceRequest_Inventory T0   WHERE T0.Id=@0  ";
                    model.ListInventory_ = DbProvider.dbApp.Fetch<AdvanceInventory_InventoryModel>(ssql, CopyFromId);

                    ssql = "SELECT T0.* FROM Tx_AdvanceRequest_Activity T0   WHERE T0.Id=@0  ";
                    model.ListActivity_ = DbProvider.dbApp.Fetch<AdvanceInventory_ActivityModel>(ssql, CopyFromId);

                    ssql = "SELECT T0.* FROM Tx_AdvanceRequest_Attachment T0   WHERE T0.Id=@0  ";
                    model.ListAttachments_ = DbProvider.dbApp.Fetch<AdvanceRequest_AttachmentModel>(ssql, CopyFromId);
                }

            }
            return model;
        }


        public AdvanceInventoryModel NavFirst(int userId)
        {
            AdvanceInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceInventory T0   WHERE T0.TransType = 'AdvanceInventory' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public AdvanceInventoryModel NavPrevious(int userId, long id = 0)
        {
            AdvanceInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceInventory", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceInventory T0   WHERE T0.TransType = 'AdvanceInventory' AND T0.Id<@Id ",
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

        public AdvanceInventoryModel NavNext(int userId, long id = 0)
        {
            AdvanceInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceInventory T0   WHERE T0.TransType = 'AdvanceInventory' AND T0.Id>@Id ",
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

        public AdvanceInventoryModel NavLast(int userId)
        {
            AdvanceInventoryModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceInventory", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceInventory T0   WHERE T0.TransType = 'AdvanceInventory' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Detail_Add(AdvanceInventory_InventoryModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceInventory_Inventory tx_AdvanceInventory_Inventory = new Tx_AdvanceInventory_Inventory();

                    CopyProperty.CopyProperties(model, tx_AdvanceInventory_Inventory, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceInventory_Inventory.Id = Id;
                    tx_AdvanceInventory_Inventory.CreatedDate = dtModified;
                    tx_AdvanceInventory_Inventory.CreatedUser = UserId;
                    tx_AdvanceInventory_Inventory.ModifiedDate = dtModified;
                    tx_AdvanceInventory_Inventory.ModifiedUser = UserId;
                    tx_AdvanceInventory_Inventory.WhsCode = model.WhsCode;
                    tx_AdvanceInventory_Inventory.DistNumber = model.DistNumber;

                    
                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceInventory_Inventory); 
                    scope.Complete();
                }
            }

            return DetId;

        }


        public void Detail_Update(AdvanceInventory_InventoryModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceInventory_Inventory tx_AdvanceInventory_Inventory = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceInventory_Inventory>((Object)model.DetId);

                    if (tx_AdvanceInventory_Inventory != null)
                    {
                        tx_AdvanceInventory_Inventory.UnitPriceTc = model.UnitPriceTc;
                        tx_AdvanceInventory_Inventory.Qty = model.Qty;
                        tx_AdvanceInventory_Inventory.WhsCode = model.WhsCode;
                        tx_AdvanceInventory_Inventory.Description = model.Description;
                        tx_AdvanceInventory_Inventory.LineTotalTc = model.LineTotalTc;
                        tx_AdvanceInventory_Inventory.WhsCode = model.WhsCode;
                        tx_AdvanceInventory_Inventory.DistNumber = model.DistNumber;

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceInventory_Inventory.ModifiedDate = dtModified;
                        tx_AdvanceInventory_Inventory.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceInventory_Inventory, tx_AdvanceInventory_Inventory.getModifiedColumns().Keys);

                       
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceInventory_InventoryModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceInventory_Inventory>((Object)model.DetId);

                         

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
        public long Activity_Add(AdvanceInventory_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceInventory_Activity tx_AdvanceInventory_Activity = new Tx_AdvanceInventory_Activity();

                    CopyProperty.CopyProperties(model, tx_AdvanceInventory_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceInventory_Activity.Id = Id;
                    tx_AdvanceInventory_Activity.CreatedDate = dtModified;
                    tx_AdvanceInventory_Activity.CreatedUser = UserId;
                    tx_AdvanceInventory_Activity.ModifiedDate = dtModified;
                    tx_AdvanceInventory_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceInventory_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Activity_Update(AdvanceInventory_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceInventory_Activity tx_AdvanceInventory_Activity = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceInventory_Activity>((Object)model.DetId);

                    if (tx_AdvanceInventory_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_AdvanceInventory_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceInventory_Activity.ModifiedDate = dtModified;
                        tx_AdvanceInventory_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceInventory_Activity, tx_AdvanceInventory_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Activity_Delete(AdvanceInventory_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceInventory_Activity>((Object)model.DetId);

                        scope.Complete();
                    }

                }
            }
        }


    }

    #endregion

}