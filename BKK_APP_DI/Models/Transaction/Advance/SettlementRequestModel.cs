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
using Models.Transaction.AdvanceRequest;
using Models.Report.ApprovalStatus;
using Models._Sap;
using SAPbobsCOM;

namespace Models.Transaction.SettlementRequest
{

    #region Models


    public class SettlementRequestModel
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
        public string IsReadySettlementExpense { get; set; } 

        //[Required(ErrorMessage = "required")]
        public string IsReadySettlementInventory { get; set; }

        public string IsReadySettlement { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        //[Required(ErrorMessage = "required")]
        public string Outlet { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public long? AdvanceRequestId { get; set; }

        public string AdvanceRequestTransNo { get; set; }
        public string BpCode { get; set; }
        public string BpName { get; set; }
        public string InTransitWhsCode { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }

        public string AdvanceType { get; set; }
        public string InventoryType { get; set; }

        //public string ProjectNo { get; set; }

        //[Required(ErrorMessage = "required")]
        //public string ProjectCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string Remark { get; set; }

        //public decimal? CostRatio { get; set; }
        public DateTime? PeriodeFromDate { get; set; }
        public DateTime? PeriodeToDate { get; set; }
        public string Lokasi { get; set; }
        public string Keperluan { get; set; }

        public List<SettlementRequest_ExpenseModel> ListExpense_ = new List<SettlementRequest_ExpenseModel>();
        public SettlementRequest_Expenses DetailExpenses_ { get; set; } 

        public List<SettlementRequest_InventoryModel> ListInventory_ = new List<SettlementRequest_InventoryModel>();
        public SettlementRequest_Inventorys DetailInventorys_ { get; set; }

        public List<SettlementRequest_ActivityModel> ListActivity_ = new List<SettlementRequest_ActivityModel>();
        public SettlementRequest_Activitys DetailActivitys_ { get; set; }

        public List<SettlementRequest_AttachmentModel> ListAttachments_ = new List<SettlementRequest_AttachmentModel>();

    }

    public class SettlementRequest_ExpenseModel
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

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class SettlementRequest_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementRequest_ExpenseModel> insertedRowValues { get; set; }
        public List<SettlementRequest_ExpenseModel> modifiedRowValues { get; set; }
    }

    public class SettlementRequest_InventoryModel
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
        public decimal? BaseQtyUom { get; set; }

        public string DistNumber { get; set; }

        public decimal? BaseQty { get; set; }
        //[Required(ErrorMessage = "required")]
        public decimal? Qty { get; set; }

        public decimal? UnitPriceTc { get; set; }

        public decimal? LineTotalTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string WhsCode { get; set; }


        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class SettlementRequest_Inventorys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementRequest_InventoryModel> insertedRowValues { get; set; }
        public List<SettlementRequest_InventoryModel> modifiedRowValues { get; set; }
    }

    public class SettlementRequest_ActivityModel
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
        public long? BaseDetId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Activity { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
    }

    public class SettlementRequest_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SettlementRequest_ActivityModel> insertedRowValues { get; set; }
        public List<SettlementRequest_ActivityModel> modifiedRowValues { get; set; }
    }

    public class SettlementRequest_AttachmentModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int FileIndex_ { get; set; }

        public long Id { get; set; }

        public long DetId { get; set; }

        public string FileName { get; set; }

        public string Guid { get; set; }

    }

    #endregion

    #region Services

    public class SettlementRequestService
    {

        public long Add(SettlementRequestModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_SettlementRequest tx_SettlementRequest = new Tx_SettlementRequest();

                    CopyProperty.CopyProperties(model, tx_SettlementRequest, false);

                    tx_SettlementRequest.TransType = "SettlementRequest";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "SettlementRequest",
                         Date = model.TransDate
                     }
                   );
                    tx_SettlementRequest.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);

                    
                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_SettlementRequest.CreatedDate = dtModified;
                    tx_SettlementRequest.CreatedUser = model._UserId;
                    tx_SettlementRequest.ModifiedDate = dtModified;
                    tx_SettlementRequest.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_SettlementRequest);
                    keyValue = Id.ToString();

                    if (tx_SettlementRequest.AdvanceRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpSettlementRequest_Expense_CopyFromAdvanceRequest] @Id   ",
                             new
                             {
                                 Id = Id
                             }
                         );

                        DbProvider.dbApp.Execute(ssqlCopyFrom);

                    }

                    if (tx_SettlementRequest.AdvanceRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpSettlementRequest_Inventory_CopyFromAdvanceRequest] @Id   ",
                             new
                             {
                                 Id = Id
                             }
                         );

                        DbProvider.dbApp.Execute(ssqlCopyFrom);

                    }

                    if (tx_SettlementRequest.AdvanceRequestId != 0)
                    {
                        var ssqlCopyFrom = PetaPoco.Sql.Builder
                         .Append(";EXEC [SpSettlementRequest_Activity_CopyFromAdvanceRequest] @Id   ",
                             new
                             {
                                 Id = Id
                             }
                         );

                        DbProvider.dbApp.Execute(ssqlCopyFrom);

                    }

                    //if (model.DetailExpenses_ != null)
                    //{
                    //    foreach (var expense in model.DetailExpenses_.insertedRowValues)
                    //    {
                    //        Detail_Add(expense, Id, model._UserId);
                    //    }
                    //}

                    //if (model.DetailInventorys_ != null)
                    //{
                    //    foreach (var inventory in model.DetailInventorys_.insertedRowValues)
                    //    {
                    //        Detail_Add(inventory, Id, model._UserId);
                    //    }
                    //}

                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementRequest), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "add", keyValue);
                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(SettlementRequestModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tx_SettlementRequest), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "update", keyValue);

                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)model.Id);

                    if (tx_SettlementRequest != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType", "IsReadySettlementExpense", "IsReadySettlementInventory" };
                        CopyProperty.CopyProperties(model, tx_SettlementRequest, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest.ModifiedDate = dtModified;
                        tx_SettlementRequest.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);

                        if (model.DetailExpenses_ != null)
                        {
                            if (model.DetailExpenses_.insertedRowValues != null)
                            {
                                foreach (var expense in model.DetailExpenses_.insertedRowValues)
                                {
                                    Detail_Add(expense, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailExpenses_.modifiedRowValues != null)
                            {
                                foreach (var expense in model.DetailExpenses_.modifiedRowValues)
                                {
                                    Detail_Update(expense, model._UserId);
                                }
                            }

                            if (model.DetailExpenses_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailExpenses_.deletedRowKeys)
                                {
                                    SettlementRequest_ExpenseModel item = new SettlementRequest_ExpenseModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if (model.DetailInventorys_ != null)
                        {
                            if (model.DetailInventorys_.insertedRowValues != null)
                            {
                                foreach (var inventory in model.DetailInventorys_.insertedRowValues)
                                {
                                    Detail_Add(inventory, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailInventorys_.modifiedRowValues != null)
                            {
                                foreach (var inventory in model.DetailInventorys_.modifiedRowValues)
                                {
                                    Detail_Update(inventory, model._UserId);
                                }
                            }

                            if (model.DetailInventorys_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailInventorys_.deletedRowKeys)
                                {
                                    SettlementRequest_InventoryModel item = new SettlementRequest_InventoryModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if (model.DetailActivitys_ != null)
                        {
                            if (model.DetailActivitys_.insertedRowValues != null)
                            {
                                foreach (var activity in model.DetailActivitys_.insertedRowValues)
                                {
                                    Detail_Add(activity, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.modifiedRowValues != null)
                            {
                                foreach (var activity in model.DetailActivitys_.modifiedRowValues)
                                {
                                    Detail_Update(activity, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailActivitys_.deletedRowKeys)
                                {
                                    SettlementRequest_ActivityModel item = new SettlementRequest_ActivityModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tx_SettlementRequest), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Waiting(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementRequest), "waiting", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "waiting", keyValue);


                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)Id);

                    if (tx_SettlementRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest.Status = "Waiting";
                        tx_SettlementRequest.ModifiedDate = dtModified;
                        tx_SettlementRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementRequest), "waiting", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "waiting", keyValue);

                    }


                    scope.Complete();

                }
            }

        }

        public void Post(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementRequest), "post", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "post", keyValue);

                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)Id);

                    if (tx_SettlementRequest != null)
                    {
                        if (Approval.ApprovalProcedure(userId, "SettlementRequest", "Tx_SettlementRequest", keyValue, tx_SettlementRequest.DepartmentCode))
                        {
                            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                            tx_SettlementRequest.Status = "Posted";
                            tx_SettlementRequest.IsAfterPosted = "Y";
                            tx_SettlementRequest.ModifiedDate = dtModified;
                            tx_SettlementRequest.ModifiedUser = userId;

                            DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);
                        }
                    }
                    //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementRequest), "post", keyValue);

                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "post", keyValue);
                    //throw new Exception("[VALIDATION] - Sedang dalam pengerjaan");

                    scope.Complete();

                }
            }

        }

        public void Approve(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementRequest), "approve", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "approve", keyValue);


                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)Id);

                    if (tx_SettlementRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest.Status = "Approve";
                        tx_SettlementRequest.ApprovalUser = userId;
                        tx_SettlementRequest.ApprovalDate = dtModified;
                        tx_SettlementRequest.ModifiedDate = dtModified;
                        tx_SettlementRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementRequest), "approve", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "approve", keyValue);

                    }


                    scope.Complete();

                }
            }

        }

        public void Reject(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementRequest), "reject", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "reject", keyValue);


                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)Id);

                    if (tx_SettlementRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest.Status = "Reject"; 
                        tx_SettlementRequest.ModifiedDate = dtModified;
                        tx_SettlementRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementRequest), "reject", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "reject", keyValue);

                    }


                    scope.Complete();

                }
            }

        }

        public void Cancel(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SettlementRequest), "cancel", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "before", typeof(Tx_SettlementRequest), "cancel", keyValue);
                    //throw new Exception("Test");
                    Tx_SettlementRequest tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)Id);

                    if (tx_SettlementRequest != null)
                    { 
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest.Status = "Cancel";
                        tx_SettlementRequest.ModifiedDate = dtModified;
                        tx_SettlementRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SettlementRequest, tx_SettlementRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SettlementRequest), "cancel", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "cancel", keyValue);

                    }


                    scope.Complete();

                }
            }
        }


        public SettlementRequestModel GetNewModel(int userId)
        {
            SettlementRequestModel model = new SettlementRequestModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft"; 
            return model;
        }

        
        public SettlementRequestModel GetById(int userId, long id = 0)
        {
            SettlementRequestModel model = null;
            if (id != 0)
            {
                Tx_SettlementRequest tx_SettlementRequest;
                tx_SettlementRequest = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest>((Object)id);

                if (tx_SettlementRequest != null)
                {
                    model = new SettlementRequestModel();
                    CopyProperty.CopyProperties(tx_SettlementRequest, model, false);

                    model.ListExpense_ = this.GetSettlementRequest_Expense(id);
                    model.ListInventory_ = this.GetSettlementRequest_Inventory(id);
                    model.ListActivity_ = this.GetSettlementRequest_Activity(id);
                    model.ListAttachments_ = this.GetSettlementRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<SettlementRequest_ExpenseModel> GetSettlementRequest_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementRequest_Expense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementRequest_ExpenseModel>(sql);
        }

        public List<SettlementRequest_InventoryModel> GetSettlementRequest_Inventory(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementRequest_Inventory T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementRequest_InventoryModel>(sql);
        }

        public List<SettlementRequest_ActivityModel> GetSettlementRequest_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SettlementRequest_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SettlementRequest_ActivityModel>(sql);
        }

        public List<SettlementRequest_AttachmentModel> GetSettlementRequest_Attachments(long id = 0)
        {
            string ssql = "SELECT T0.Id, T0.DetId, T0.FileName  "
                            + " FROM Tx_SettlementRequest_Attachment T0 "
                            + " WHERE T0.Id=@Id";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<SettlementRequest_AttachmentModel>(sql);
        }

        public SettlementRequestModel GetCopyFrom(int userId, string CopyFromForm = "", long CopyFromId = 0)
        {
            SettlementRequestModel model = null;
            if (CopyFromForm == "AdvanceRequest")
            {
                if (CopyFromId != 0)
                {
                    string ssql;
                    ssql = @"SELECT  TOP 1  
                            T0.Id AS AdvanceRequestId, 
                            T0.AdvanceType , 
                            T0.InventoryType , 
                            T0.DepartmentCode , 
                            T0.BpCode,
                            T0.BpName,
                            T0.InTransitWhsCode,
                            T0.Outlet ,
                            T0.PeriodeFromDate , 
                            T0.PeriodeToDate,
                            T0.Lokasi,
                            T0.Keperluan,
                            T0.TransNo AS AdvanceRequestTransNo, 
                            T0.[TransDate] , 
                            'Draft' AS [Status]  
                            FROM Tx_AdvanceRequest T0    
                            WHERE T0.Id=@0 AND T0.Status = 'Posted' AND T0.IsAfterPosted = 'Y' AND ( T0.IsReadyAdvanceExpense = 'N' OR T0.IsReadyAdvanceInventory = 'N' ) AND ISNULL(T0.IsReadySettlement,'') = 'Y' ";

                    model = DbProvider.dbApp.SingleOrDefault<SettlementRequestModel>(ssql, CopyFromId);

                    if (model != null)
                    {

                        model.TransDate = DateTime.Now.Date;

                        ssql = @"SELECT T0.*, T0.AmountTc AS BaseAmountTc 
                             FROM Tx_AdvanceRequest_Expense T0 
                             INNER JOIN Tx_AdvanceRequest T1 ON T1.Id = T0.Id
                             WHERE T0.Id=@0 AND T1.Status = 'Posted' AND T1.IsAfterPosted = 'Y' 
                             AND ( T1.IsReadyAdvanceExpense = 'N' OR T1.IsReadyAdvanceInventory = 'N' ) 
                             AND ISNULL(T1.IsReadySettlement,'') = 'Y' 
                             
                            "
                            ;
                        model.ListExpense_ = DbProvider.dbApp.Fetch<SettlementRequest_ExpenseModel>(ssql, CopyFromId);

                        ssql = @"SELECT T2.*, T2.Qty AS BaseQty, T2.DistNumber, T2.WhsCode  FROM Tx_AdvanceRequest_Inventory T0   
                             INNER JOIN Tx_AdvanceRequest T1 ON T1.Id = T0.Id 
                             INNER JOIN Tx_AdvanceInventory_Inventory T2 ON T2.BaseDetId = T0.DetId 
                             INNER JOIN Tx_AdvanceInventory T3 ON T3.Id = T2.Id AND T3.IsAfterPosted = 'Y' AND T3.Status = 'Posted'
                             WHERE T0.Id=@0  AND T1.Status = 'Posted' AND T1.IsAfterPosted = 'Y' AND ( T1.IsReadyAdvanceExpense = 'N' OR T1.IsReadyAdvanceInventory = 'N' ) AND ISNULL(T1.IsReadySettlement,'') = 'Y' ";
                        model.ListInventory_ = DbProvider.dbApp.Fetch<SettlementRequest_InventoryModel>(ssql, CopyFromId);

                        ssql = @"SELECT T0.*,T0.DetId AS BaseDetId
                             FROM Tx_AdvanceRequest_Activity T0   
                             INNER JOIN Tx_AdvanceRequest T1 ON T1.Id = T0.Id 
                             WHERE T0.Id=@0  AND T1.Status = 'Posted' AND T1.IsAfterPosted = 'Y' AND ( T1.IsReadyAdvanceExpense = 'N' OR T1.IsReadyAdvanceInventory = 'N' ) AND ISNULL(T1.IsReadySettlement,'') = 'Y' ";
                        model.ListActivity_ = DbProvider.dbApp.Fetch<SettlementRequest_ActivityModel>(ssql, CopyFromId);

                    }
                }

            }
            return model;
        }

        public SettlementRequestModel NavFirst(int userId)
        {
            SettlementRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_SettlementRequest T0   WHERE T0.TransType = 'SettlementRequest' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public SettlementRequestModel NavPrevious(int userId, long id = 0)
        {
            SettlementRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementRequest", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementRequest T0   WHERE T0.TransType = 'SettlementRequest' AND T0.Id<@Id ",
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

        public SettlementRequestModel NavNext(int userId, long id = 0)
        {
            SettlementRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_SettlementRequest T0   WHERE T0.TransType = 'SettlementRequest' AND T0.Id>@Id ",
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

        public SettlementRequestModel NavLast(int userId)
        {
            SettlementRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SettlementRequest T0   WHERE T0.TransType = 'SettlementRequest' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Detail_Add(SettlementRequest_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Expense tx_SettlementRequest_Expense = new Tx_SettlementRequest_Expense();

                    CopyProperty.CopyProperties(model, tx_SettlementRequest_Expense, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementRequest_Expense.Id = Id;
                    tx_SettlementRequest_Expense.CreatedDate = dtModified;
                    tx_SettlementRequest_Expense.CreatedUser = UserId;
                    tx_SettlementRequest_Expense.ModifiedDate = dtModified;
                    tx_SettlementRequest_Expense.ModifiedUser = UserId;

                    
                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementRequest_Expense); 
                    scope.Complete();
                }
            }

            return DetId;

        }


        public void Detail_Update(SettlementRequest_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Expense tx_SettlementRequest_Expense = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest_Expense>((Object)model.DetId);

                    if (tx_SettlementRequest_Expense != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_SettlementRequest_Expense, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest_Expense.ModifiedDate = dtModified;
                        tx_SettlementRequest_Expense.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementRequest_Expense, tx_SettlementRequest_Expense.getModifiedColumns().Keys);

                       
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementRequest_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementRequest_Expense>((Object)model.DetId);

                         

                        scope.Complete();
                    }

                }
            }
        }

        public long Detail_Add(SettlementRequest_InventoryModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Inventory tx_SettlementRequest_Inventory = new Tx_SettlementRequest_Inventory();

                    CopyProperty.CopyProperties(model, tx_SettlementRequest_Inventory, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementRequest_Inventory.Id = Id;
                    tx_SettlementRequest_Inventory.CreatedDate = dtModified;
                    tx_SettlementRequest_Inventory.CreatedUser = UserId;
                    tx_SettlementRequest_Inventory.ModifiedDate = dtModified;
                    tx_SettlementRequest_Inventory.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementRequest_Inventory);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SettlementRequest_InventoryModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Inventory tx_SettlementRequest_Inventory = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest_Inventory>((Object)model.DetId);

                    if (tx_SettlementRequest_Inventory != null)
                    { 

                        var exceptColumns = new string[] { "DetId", "Id" , "WhsCode"};
                        CopyProperty.CopyProperties(model, tx_SettlementRequest_Inventory, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest_Inventory.ModifiedDate = dtModified;
                        tx_SettlementRequest_Inventory.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementRequest_Inventory, tx_SettlementRequest_Inventory.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementRequest_InventoryModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementRequest_Inventory>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

        //Detail Activity
        public long Detail_Add(SettlementRequest_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Activity tx_SettlementRequest_Activity = new Tx_SettlementRequest_Activity();

                    CopyProperty.CopyProperties(model, tx_SettlementRequest_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SettlementRequest_Activity.Id = Id;
                    tx_SettlementRequest_Activity.CreatedDate = dtModified;
                    tx_SettlementRequest_Activity.CreatedUser = UserId;
                    tx_SettlementRequest_Activity.ModifiedDate = dtModified;
                    tx_SettlementRequest_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_SettlementRequest_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SettlementRequest_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SettlementRequest_Activity tx_SettlementRequest_Activity = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest_Activity>((Object)model.DetId);

                    if (tx_SettlementRequest_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_SettlementRequest_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SettlementRequest_Activity.ModifiedDate = dtModified;
                        tx_SettlementRequest_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SettlementRequest_Activity, tx_SettlementRequest_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SettlementRequest_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SettlementRequest_Activity>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }


        //Detail Attachment
        public long Detail_Add(SettlementRequest_AttachmentModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    //##LockMantap:Bpk
                    //-------------------------------
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_SettlementRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SettlementRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SettlementRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                    sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                    DbProvider.dbApp.Execute(sqlLockRow);
                    //-------------------------------

                    Tx_SettlementRequest_Attachment Tx_SettlementRequest_Attachment = new Tx_SettlementRequest_Attachment();

                    CopyProperty.CopyProperties(model, Tx_SettlementRequest_Attachment, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    Tx_SettlementRequest_Attachment.CreatedDate = dtModified;
                    Tx_SettlementRequest_Attachment.CreatedUser = model._UserId;
                    Tx_SettlementRequest_Attachment.ModifiedDate = dtModified;
                    Tx_SettlementRequest_Attachment.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(Tx_SettlementRequest_Attachment);
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "after", typeof(Tx_SettlementRequest), "add", keyValue);

                    scope.Complete();
                }
            }

            return Id;

        }

        public long Detail_Add(List<SettlementRequest_AttachmentModel> ListModel)
        {
            long Id = 0;

            if (ListModel != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    if (ListModel.Count > 0)
                    {

                        //##LockMantap:Bpk
                        //-------------------------------
                        string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_SettlementRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SettlementRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SettlementRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, ListModel[0].Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                    }

                    for (int i = 0; i < ListModel.Count; i++)
                    {
                        Tx_SettlementRequest_Attachment Tx_SettlementRequest_Attachment = new Tx_SettlementRequest_Attachment();
                        var model = ListModel[i];

                        CopyProperty.CopyProperties(model, Tx_SettlementRequest_Attachment, false);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        Tx_SettlementRequest_Attachment.CreatedDate = dtModified;
                        Tx_SettlementRequest_Attachment.CreatedUser = model._UserId;
                        Tx_SettlementRequest_Attachment.ModifiedDate = dtModified;
                        Tx_SettlementRequest_Attachment.ModifiedUser = model._UserId;

                        String keyValue;
                        Id = (long)DbProvider.dbApp.Insert(Tx_SettlementRequest_Attachment);
                        keyValue = Id.ToString();

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "after", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);
                    }

                    scope.Complete();
                }
            }

            return Id;

        }

        public int Detail_Delete(SettlementRequest_AttachmentModel model)
        {
            int res = 0;

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {

                        //##LockMantap:Bpk
                        //-------------------------------
                        string sqlLockRow = @"
                                   SELECT T0.Id FROM Tx_SettlementRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SettlementRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SettlementRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                        String keyValue = model.DetId.ToString();

                        //SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "before", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);

                        res = DbProvider.dbApp.Delete<Tx_SettlementRequest_Attachment>((Object)model.DetId);

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SettlementRequest", "after", typeof(Tx_SettlementRequest_Attachment), "add", keyValue);

                        scope.Complete();
                    }

                }
            }

            return res;
        }

        public SettlementRequest_AttachmentModel GetSettlementRequest_AttachmentByKey(long detId = 0)
        {
            SettlementRequest_AttachmentModel model = null;
            if (detId != 0)
            {
                Tx_SettlementRequest_Attachment tx_SettlementRequest_Attachment;
                tx_SettlementRequest_Attachment = DbProvider.dbApp.SingleOrDefault<Tx_SettlementRequest_Attachment>((Object)detId);

                if (tx_SettlementRequest_Attachment != null)
                {
                    model = new SettlementRequest_AttachmentModel();
                    CopyProperty.CopyProperties(tx_SettlementRequest_Attachment, model, false);

                }
            }

            return model;
        }

        public List<ApprovalStatus_DetailStatusModel> GetDetail(int? UserId, int? ApprId)
        {
            string ssql = ";EXEC SpApprovalStatus_GetDetail @0,@1  ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_DetailStatusModel>(ssql, UserId, ApprId);
        }

    }

    #endregion

}