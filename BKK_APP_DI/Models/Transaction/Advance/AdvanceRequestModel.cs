
using Models._PetaPoco;
using Models._Sap;
using Models._Utils;
using Models.Report.ApprovalStatus;
using PetaPoco;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Security;

namespace Models.Transaction.AdvanceRequest
{

    #region Models


    public class AdvanceRequestModel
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
        public string IsReadyAdvanceExpense { get; set; }

        //[Required(ErrorMessage = "required")]
        public string IsReadyAdvanceInventory { get; set; }
        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }
        //public DateTime? PostingDate { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }

        [Required(ErrorMessage = "required")]
        public string AdvanceType { get; set; }
        public string InventoryType { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        //[Required(ErrorMessage = "required")]
        public string Outlet { get; set; }

        //public string ProjectNo { get; set; }
        //[Required(ErrorMessage = "required")]
        //public string ProjectCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string Remark { get; set; }
        //public string JrnlRemark { get; set; }
        public DateTime? PeriodeFromDate { get; set; }
        public DateTime? PeriodeToDate { get; set; }
        public string Lokasi { get; set; }
        public string Keperluan { get; set; }
        public string BpCode { get; set; }
        public string BpName { get; set; }
        public string InTransitWhsCode { get; set; }

        //public decimal? CostRatio { get; set; }

        public bool CanUpdateAfterPost { get; set; }

        public List<AdvanceRequest_ExpenseModel> ListExpense_ = new List<AdvanceRequest_ExpenseModel>();
        public AdvanceRequest_Expenses DetailExpenses_ { get; set; }

        public List<AdvanceRequest_InventoryModel> ListInventory_ = new List<AdvanceRequest_InventoryModel>();
        public AdvanceRequest_Inventorys DetailInventorys_ { get; set; }

        public List<AdvanceRequest_ActivityModel> ListActivity_ = new List<AdvanceRequest_ActivityModel>();
        public AdvanceRequest_Activitys DetailActivitys_ { get; set; }

        public List<AdvanceRequest_AttachmentModel> ListAttachments_ = new List<AdvanceRequest_AttachmentModel>();

    }

    public class AdvanceRequest_ExpenseModel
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

    public class AdvanceRequest_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceRequest_ExpenseModel> insertedRowValues { get; set; }
        public List<AdvanceRequest_ExpenseModel> modifiedRowValues { get; set; }
    }


    public class AdvanceRequest_InventoryModel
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
        //[Required(ErrorMessage = "required")]
        public decimal? Qty { get; set; }

        public decimal? BaseUnitPriceTc { get; set; }

        public decimal? UnitPriceTc { get; set; }

        public decimal? LineTotalTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string WhsCode { get; set; }


        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }
    }

    public class AdvanceRequest_Inventorys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceRequest_InventoryModel> insertedRowValues { get; set; }
        public List<AdvanceRequest_InventoryModel> modifiedRowValues { get; set; }
    }

    public class AdvanceRequest_ActivityModel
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

    public class AdvanceRequest_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<AdvanceRequest_ActivityModel> insertedRowValues { get; set; }
        public List<AdvanceRequest_ActivityModel> modifiedRowValues { get; set; }
    }

    public class AdvanceRequest_AttachmentModel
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

    public class AdvanceRequestService
    {

        public long Add(AdvanceRequestModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_AdvanceRequest tx_AdvanceRequest = new Tx_AdvanceRequest();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequest, false);

                    tx_AdvanceRequest.TransType = "AdvanceRequest";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "AdvanceRequest",
                         Date = model.TransDate
                     }
                   );
                    tx_AdvanceRequest.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_AdvanceRequest.CreatedDate = dtModified;
                    tx_AdvanceRequest.CreatedUser = model._UserId;
                    tx_AdvanceRequest.ModifiedDate = dtModified;
                    tx_AdvanceRequest.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_AdvanceRequest);
                    keyValue = Id.ToString();

                    if (model.DetailExpenses_ != null)
                    {
                        foreach (var expense in model.DetailExpenses_.insertedRowValues)
                        {
                            Detail_Add(expense, Id, model._UserId);
                        }
                    }

                    if (model.DetailInventorys_ != null)
                    {
                        foreach (var inventory in model.DetailInventorys_.insertedRowValues)
                        {
                            Detail_Add(inventory, Id, model._UserId);
                        }
                    }

                    if (model.DetailActivitys_ != null)
                    {
                        foreach (var activity in model.DetailActivitys_.insertedRowValues)
                        {
                            Detail_Add(activity, Id, model._UserId);
                        }
                    }

                    //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_AdvanceRequest), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(AdvanceRequestModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_AdvanceRequest), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequest", "before", typeof(Tx_AdvanceRequest), "update", keyValue);


                    Tx_AdvanceRequest tx_AdvanceRequest = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest>((Object)model.Id);

                    if (tx_AdvanceRequest != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType", "IsReadyAdvanceExpense", "IsReadyAdvanceInventory" };
                        CopyProperty.CopyProperties(model, tx_AdvanceRequest, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequest.ModifiedDate = dtModified;
                        tx_AdvanceRequest.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequest, tx_AdvanceRequest.getModifiedColumns().Keys);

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
                                    AdvanceRequest_ExpenseModel item = new AdvanceRequest_ExpenseModel();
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
                                    AdvanceRequest_InventoryModel item = new AdvanceRequest_InventoryModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        if (model.DetailActivitys_ != null)
                        {
                            if (model.DetailActivitys_.insertedRowValues != null)
                            {
                                foreach (var expense in model.DetailActivitys_.insertedRowValues)
                                {
                                    Detail_Add(expense, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.modifiedRowValues != null)
                            {
                                foreach (var expense in model.DetailActivitys_.modifiedRowValues)
                                {
                                    Detail_Update(expense, model._UserId);
                                }
                            }

                            if (model.DetailActivitys_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailActivitys_.deletedRowKeys)
                                {
                                    AdvanceRequest_ActivityModel item = new AdvanceRequest_ActivityModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_AdvanceRequest), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "update", keyValue);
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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceRequest), "post", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "AdvanceRequest", "before", typeof(Tx_AdvanceRequest), "post", keyValue);

                    Tx_AdvanceRequest tx_AdvanceRequest = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest>((Object)Id);

                    if (tx_AdvanceRequest != null)
                    {
                        if (Approval.ApprovalProcedure(userId, "AdvanceRequest", "Tx_AdvanceRequest", keyValue, tx_AdvanceRequest.DepartmentCode))
                        {
                            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                            tx_AdvanceRequest.Status = "Posted";
                            tx_AdvanceRequest.IsAfterPosted = "Y";
                            tx_AdvanceRequest.ModifiedDate = dtModified;
                            tx_AdvanceRequest.ModifiedUser = userId;

                            DbProvider.dbApp.Update(tx_AdvanceRequest, tx_AdvanceRequest.getModifiedColumns().Keys);
                        }
                    }
                    //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceRequest), "post", keyValue);

                    SpNotif.SpSysControllerTransNotif(userId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "post", keyValue);
                    //throw new Exception("[VALIDATION] - Sedang dalam pengerjaan");

                    scope.Complete();

                }
            }

            //String keyValue;
            //keyValue = Id.ToString();
            //AdvanceRequestModel model = GetById(userId, Id);

            ////SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceRequest), "post", keyValue);

            //SAPbobsCOM.Company oCompany = null;// SAPCachedCompany.GetCompany();
            //try
            //{
            //    oCompany = SAPCachedCompany.GetCompany();

            //    oCompany.StartTransaction();

            //    SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequest", "before", typeof(Tx_AdvanceRequest), "post", keyValue);

            //    //##LockMantap:Tx_AdvanceRequest
            //    //-------------------------------
            //    string sqlLockRow = @"
            //                       SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
            //                        SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceRequest_Expense T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_AdvanceRequest_Expense T0_ WHERE T0_.Id={0})   ;
            //                        SELECT T0.Id FROM [{1}].DBO.Tx_AdvanceRequest_Inventory T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM [{1}].DBO.Tx_AdvanceRequest_Inventory T0_ WHERE T0_.Id={0})   ;
            //                        SELECT 1 AS Idu                                        
            //                        ";
            //    sqlLockRow = string.Format(sqlLockRow, keyValue, DbProvider.dbApp_Name);
            //    //DbProvider.dbApp.Execute(sqlLockRow);
            //    SapCompany.ExecuteQuery(oCompany, sqlLockRow);
            //    //-------------------------------

            //    if (DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.AdvanceType,'') FROM Tx_AdvanceRequest T0 WHERE T0.Id=" + Id.ToString()) == "Expense")
            //    {
            //        AddOutgoingPayment(oCompany, userId, Id);
            //    }

            //    var sql1 = "UPDATE T0 SET   "
            //        + " T0.Status='Posted',"
            //        + " T0.IsAfterPosted ='Y',"
            //        + " T0.ModifiedUser=" + userId.ToString() + ","
            //        + " T0.ModifiedDate=GETDATE(), "
            //        + " T0.PostingDate=GETDATE() "
            //        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceRequest T0 "
            //        + " WHERE T0.Id=" + Id.ToString();

            //    SapCompany.ExecuteQuery(oCompany, sql1);

            //    //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceRequest), "post", keyValue);
            //    SpNotif.SpSysControllerTransNotif(oCompany, userId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "post", keyValue);

            //    //------------------
            //    //Approval
            //    //-----------------
            //    //proses comit ada di dalam procedure ya
            //    var deptCode = GeneralGetList.GetDepartmentCode(oCompany, "Tx_AdvanceRequest", keyValue);
            //    Approval.ApprovalProcedure(oCompany, userId, "AdvanceRequest", "Tx_AdvanceRequest", keyValue, deptCode);
            //    if (oCompany.InTransaction)
            //    {
            //        oCompany.EndTransaction(BoWfTransOpt.wf_Commit);
            //    }
            //}

            //catch (Exception ex)
            //{

            //    if (oCompany.InTransaction)
            //    {
            //        oCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
            //    }

            //    throw ex;
            //}
            //finally
            //{
            //    SapCompany.CleanUpGCCollect();
            //    SAPCachedCompany.Release(oCompany);
            //}

        }

        public void Approve(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();

            SAPbobsCOM.Company oCompany = SAPCachedCompany.GetCompany();

            try
            {


                oCompany.StartTransaction();

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_AdvanceRequest), "approve", keyValue);
                SpNotif.SpSysControllerTransNotif(userId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "approve", keyValue);


                if (DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.AdvanceType,'') FROM Tx_AdvanceRequest T0 WHERE T0.Id=" + Id.ToString()) == "Expense")
                {
                    AddOutgoingPayment(oCompany, userId, Id);
                }

                var sql1 = "UPDATE T0 SET   "
                        + " T0.Status='Approve',"
                        + " T0.IsAfterPosted ='Y',"
                        + " T0.ModifiedUser=" + userId.ToString() + ","
                        + " T0.ModifiedDate=GETDATE() , "
                        + " T0.ApprovalUser=" + userId.ToString() + ","
                        + " T0.ApprovalDate=GETDATE() "
                        + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceRequest T0 "
                        + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);


                SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_AdvanceRequest), "approve", keyValue);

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


        public void Cancel(int userId, long Id)
        {
            String keyValue;
            keyValue = Id.ToString();


            SAPbobsCOM.Company oCompany = SAPCachedCompany.GetCompany();

            try
            {

                oCompany.StartTransaction();

                //SpNotif.SpSysTransNotif(oCompany, userId, "before", typeof(Tx_AdvanceRequest), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany,userId, "AdvanceRequest", "before", typeof(Tx_AdvanceRequest), "cancel", keyValue);

                CancelPayment(oCompany, userId, Id);

                string sql1 = "UPDATE T0 SET   "
                       + " T0.Status='Cancel',"
                       + " T0.ModifiedUser=" + userId.ToString() + ","
                       + " T0.ModifiedDate=GETDATE() "
                       + " FROM [" + DbProvider.dbApp_Name + "].dbo.Tx_AdvanceRequest T0 "
                       + " WHERE T0.Id=" + Id.ToString();

                SapCompany.ExecuteQuery(oCompany, sql1);

                //SpNotif.SpSysTransNotif(oCompany, userId, "after", typeof(Tx_AdvanceRequest), "cancel", keyValue);
                SpNotif.SpSysControllerTransNotif(oCompany,userId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "cancel", keyValue);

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

        public void Reject(int userId, long Id)
        {
            if (Id != 0)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_AdvanceRequest), "reject", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "AdvanceRequest", "before", typeof(Tx_AdvanceRequest), "reject", keyValue);

                    Tx_AdvanceRequest tx_AdvanceRequest = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest>((Object)Id);

                    if (tx_AdvanceRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequest.Status = "Reject";
                        tx_AdvanceRequest.ModifiedDate = dtModified;
                        tx_AdvanceRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_AdvanceRequest, tx_AdvanceRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_AdvanceRequest), "reject", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "AdvanceRequest", "after", typeof(Tx_AdvanceRequest), "reject", keyValue);

                    }


                    scope.Complete();

                }
            }

        }

        public AdvanceRequestModel GetNewModel(int userId)
        {
            AdvanceRequestModel model = new AdvanceRequestModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft";
            model.AdvanceType = "Expense";
            model.DepartmentCode = GeneralGetList.GetUserDepartmentByUserId(userId);
            model.Outlet = GeneralGetList.GetUserOutletByUserId(userId);
            return model;
        }


        public AdvanceRequestModel GetById(int userId, long id = 0)
        {
            int RoleId = 0;
            if (userId != 1)
            {
                RoleId = Models._PetaPoco.DbProvider.dbApp.ExecuteScalar<int>("SELECT TOP 1 ISNULL(T0.RoleId,0) FROM Tm_User T0 WHERE T0.Id=@0", userId);
            }

            AdvanceRequestModel model = null;
            if (id != 0)
            {
                Tx_AdvanceRequest tx_AdvanceRequest;
                tx_AdvanceRequest = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest>((Object)id);

                if (tx_AdvanceRequest != null)
                {
                    model = new AdvanceRequestModel();
                    CopyProperty.CopyProperties(tx_AdvanceRequest, model, false);

                    model.ListExpense_ = this.GetAdvanceRequest_Expense(id);
                    model.ListInventory_ = this.GetAdvanceRequest_Inventory(id);
                    model.ListActivity_ = this.GetAdvanceRequest_Activity(id);
                    model.ListAttachments_ = this.GetAdvanceRequest_Attachments(id);
                }

                string strCanChangeInGroup = "N";
                if (RoleId == 6 || userId == 1) 
                {
                    strCanChangeInGroup = Models._PetaPoco.DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 'Y' " +
                    "FROM Tx_AdvanceRequest T0 " +
                    "INNER JOIN Tx_AdvanceRequestGroup_Request T1 ON T1.BaseId = T0.Id " +
                    "INNER JOIN Tx_AdvanceRequestGroup T2 ON T1.Id = T2.Id " +
                    "WHERE T0.[Status] = 'Posted' " +
                    "AND T0.ApprovalStatus = 'Approve' " +
                    "AND T2.[Status] = 'Draft'  " +
                    "AND T0.Id=@0", id);
                    
                }
                model.CanUpdateAfterPost = (strCanChangeInGroup == "Y");
            }

            return model;
        }

        public List<AdvanceRequest_ExpenseModel> GetAdvanceRequest_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceRequest_Expense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceRequest_ExpenseModel>(sql);
        }

        public List<AdvanceRequest_InventoryModel> GetAdvanceRequest_Inventory(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceRequest_Inventory T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceRequest_InventoryModel>(sql);
        }

        public List<AdvanceRequest_ActivityModel> GetAdvanceRequest_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_AdvanceRequest_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<AdvanceRequest_ActivityModel>(sql);
        }

        public List<AdvanceRequest_AttachmentModel> GetAdvanceRequest_Attachments(long id = 0)
        {
            string ssql = "SELECT T0.Id, T0.DetId, T0.FileName  "
                            + " FROM Tx_AdvanceRequest_Attachment T0 "
                            + " WHERE T0.Id=@Id";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<AdvanceRequest_AttachmentModel>(sql);
        }

        public AdvanceRequestModel NavFirst(int userId)
        {
            AdvanceRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequest T0   WHERE T0.TransType = 'AdvanceRequest' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public AdvanceRequestModel NavPrevious(int userId, long id = 0)
        {
            AdvanceRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequest T0   WHERE T0.TransType = 'AdvanceRequest' AND T0.Id<@Id ",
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

        public AdvanceRequestModel NavNext(int userId, long id = 0)
        {
            AdvanceRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequest T0   WHERE T0.TransType = 'AdvanceRequest' AND T0.Id>@Id ",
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

        public AdvanceRequestModel NavLast(int userId)
        {
            AdvanceRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_AdvanceRequest T0   WHERE T0.TransType = 'AdvanceRequest' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }


        //Detail Expense
        public long Detail_Add(AdvanceRequest_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Expense tx_AdvanceRequest_Expense = new Tx_AdvanceRequest_Expense();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequest_Expense, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceRequest_Expense.Id = Id;
                    tx_AdvanceRequest_Expense.CreatedDate = dtModified;
                    tx_AdvanceRequest_Expense.CreatedUser = UserId;
                    tx_AdvanceRequest_Expense.ModifiedDate = dtModified;
                    tx_AdvanceRequest_Expense.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceRequest_Expense);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceRequest_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Expense tx_AdvanceRequest_Expense = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest_Expense>((Object)model.DetId);

                    if (tx_AdvanceRequest_Expense != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_AdvanceRequest_Expense, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequest_Expense.ModifiedDate = dtModified;
                        tx_AdvanceRequest_Expense.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequest_Expense, tx_AdvanceRequest_Expense.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceRequest_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceRequest_Expense>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }


        //Detail Inventory
        public long Detail_Add(AdvanceRequest_InventoryModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Inventory tx_AdvanceRequest_Inventory = new Tx_AdvanceRequest_Inventory();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequest_Inventory, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceRequest_Inventory.Id = Id;
                    tx_AdvanceRequest_Inventory.CreatedDate = dtModified;
                    tx_AdvanceRequest_Inventory.CreatedUser = UserId;
                    tx_AdvanceRequest_Inventory.ModifiedDate = dtModified;
                    tx_AdvanceRequest_Inventory.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceRequest_Inventory);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceRequest_InventoryModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Inventory tx_AdvanceRequest_Inventory = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest_Inventory>((Object)model.DetId);

                    if (tx_AdvanceRequest_Inventory != null)
                    {

                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_AdvanceRequest_Inventory, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequest_Inventory.ModifiedDate = dtModified;
                        tx_AdvanceRequest_Inventory.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequest_Inventory, tx_AdvanceRequest_Inventory.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceRequest_InventoryModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceRequest_Inventory>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }


        //Detail Activity
        public long Detail_Add(AdvanceRequest_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Activity tx_AdvanceRequest_Activity = new Tx_AdvanceRequest_Activity();

                    CopyProperty.CopyProperties(model, tx_AdvanceRequest_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_AdvanceRequest_Activity.Id = Id;
                    tx_AdvanceRequest_Activity.CreatedDate = dtModified;
                    tx_AdvanceRequest_Activity.CreatedUser = UserId;
                    tx_AdvanceRequest_Activity.ModifiedDate = dtModified;
                    tx_AdvanceRequest_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_AdvanceRequest_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(AdvanceRequest_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_AdvanceRequest_Activity tx_AdvanceRequest_Activity = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest_Activity>((Object)model.DetId);

                    if (tx_AdvanceRequest_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_AdvanceRequest_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_AdvanceRequest_Activity.ModifiedDate = dtModified;
                        tx_AdvanceRequest_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_AdvanceRequest_Activity, tx_AdvanceRequest_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(AdvanceRequest_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_AdvanceRequest_Activity>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

        //Detail Attachment
        public long Detail_Add(AdvanceRequest_AttachmentModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    //##LockMantap:Bpk
                    //-------------------------------
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_AdvanceRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_AdvanceRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_AdvanceRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                    sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                    DbProvider.dbApp.Execute(sqlLockRow);
                    //-------------------------------

                    Tx_AdvanceRequest_Attachment Tx_AdvanceRequest_Attachment = new Tx_AdvanceRequest_Attachment();

                    CopyProperty.CopyProperties(model, Tx_AdvanceRequest_Attachment, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    Tx_AdvanceRequest_Attachment.CreatedDate = dtModified;
                    Tx_AdvanceRequest_Attachment.CreatedUser = model._UserId;
                    Tx_AdvanceRequest_Attachment.ModifiedDate = dtModified;
                    Tx_AdvanceRequest_Attachment.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(Tx_AdvanceRequest_Attachment);
                    keyValue = Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_AdvanceRequest_Attachment), "add", keyValue);


                    scope.Complete();
                }
            }

            return Id;

        }

        public long Detail_Add(List<AdvanceRequest_AttachmentModel> ListModel)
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
                                    SELECT T0.Id FROM Tx_AdvanceRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_AdvanceRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_AdvanceRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, ListModel[0].Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                    }

                    for (int i = 0; i < ListModel.Count; i++)
                    {
                        Tx_AdvanceRequest_Attachment Tx_AdvanceRequest_Attachment = new Tx_AdvanceRequest_Attachment();
                        var model = ListModel[i];

                        CopyProperty.CopyProperties(model, Tx_AdvanceRequest_Attachment, false);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        Tx_AdvanceRequest_Attachment.CreatedDate = dtModified;
                        Tx_AdvanceRequest_Attachment.CreatedUser = model._UserId;
                        Tx_AdvanceRequest_Attachment.ModifiedDate = dtModified;
                        Tx_AdvanceRequest_Attachment.ModifiedUser = model._UserId;

                        String keyValue;
                        Id = (long)DbProvider.dbApp.Insert(Tx_AdvanceRequest_Attachment);
                        keyValue = Id.ToString();

                        SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_AdvanceRequest_Attachment), "add", keyValue);
                    }

                    scope.Complete();
                }
            }

            return Id;

        }

        public int Detail_Delete(AdvanceRequest_AttachmentModel model)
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
                                   SELECT T0.Id FROM Tx_AdvanceRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_AdvanceRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_AdvanceRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                        String keyValue = model.DetId.ToString();

                        SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_AdvanceRequest_Attachment), "add", keyValue);

                        res = DbProvider.dbApp.Delete<Tx_AdvanceRequest_Attachment>((Object)model.DetId);

                        SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_AdvanceRequest_Attachment), "add", keyValue);

                        scope.Complete();
                    }

                }
            }

            return res;
        }

        public AdvanceRequest_AttachmentModel GetAdvanceRequest_AttachmentByKey(long detId = 0)
        {
            AdvanceRequest_AttachmentModel model = null;
            if (detId != 0)
            {
                Tx_AdvanceRequest_Attachment tx_AdvanceRequest_Attachment;
                tx_AdvanceRequest_Attachment = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest_Attachment>((Object)detId);

                if (tx_AdvanceRequest_Attachment != null)
                {
                    model = new AdvanceRequest_AttachmentModel();
                    CopyProperty.CopyProperties(tx_AdvanceRequest_Attachment, model, false);

                }
            }

            return model;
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

            rsOutgoingPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceRequest_SapAddOutgoingPayment] '" + Id.ToString() + "'");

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

            rsPayment = _Utils.SapCompany.GetRs(oCompany, "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpAdvanceRequest_SapCancelPayment] '" + Id.ToString() + "'");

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

        public List<ApprovalStatus_DetailStatusModel> GetDetail(int? UserId, int? ApprId)
        {
            string ssql = ";EXEC SpApprovalStatus_GetDetail @0,@1  ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_DetailStatusModel>(ssql, UserId, ApprId);
        }

    }

    #endregion

}