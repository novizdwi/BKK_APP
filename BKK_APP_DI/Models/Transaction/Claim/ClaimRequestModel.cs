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
using Models.Report.ApprovalStatus;

namespace Models.Transaction.ClaimRequest
{

    #region Models


    public class ClaimRequestModel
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
        public string IsReadyClaimExpense { get; set; }

        //[Required(ErrorMessage = "required")]
        //public string IsReadyAdvanceInventory { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        public string Outlet { get; set; }
        public long AdvanceRequestId { get; set; }

        //[Required(ErrorMessage = "required")]
        public string AdvanceRequestTransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public string Remark { get; set; }
        public DateTime? PeriodeFromDate { get; set; }
        public DateTime? PeriodeToDate { get; set; }
        public string Lokasi { get; set; }
        public string Keperluan { get; set; }

        //public string ProjectNo { get; set; }
        ////[Required(ErrorMessage = "required")]
        //public string ProjectCode { get; set; }



        public List<ClaimRequest_ExpenseModel> ListExpense_ = new List<ClaimRequest_ExpenseModel>();
        public ClaimRequest_Expenses DetailExpenses_ { get; set; }

        public List<ClaimRequest_ActivityModel> ListActivity_ = new List<ClaimRequest_ActivityModel>();
        public ClaimRequest_Activitys DetailActivitys_ { get; set; }

        public List<ClaimRequest_AttachmentModel> ListAttachments_ = new List<ClaimRequest_AttachmentModel>();

    }

    public class ClaimRequest_ExpenseModel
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

    public class ClaimRequest_Expenses
    {
        public List<long> deletedRowKeys { get; set; }
        public List<ClaimRequest_ExpenseModel> insertedRowValues { get; set; }
        public List<ClaimRequest_ExpenseModel> modifiedRowValues { get; set; }
    }

    public class ClaimRequest_ActivityModel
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

    public class ClaimRequest_Activitys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<ClaimRequest_ActivityModel> insertedRowValues { get; set; }
        public List<ClaimRequest_ActivityModel> modifiedRowValues { get; set; }
    }

    public class ClaimRequest_AttachmentModel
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

    public class ClaimRequestService
    {

        public long Add(ClaimRequestModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_ClaimRequest tx_ClaimRequest = new Tx_ClaimRequest();

                    CopyProperty.CopyProperties(model, tx_ClaimRequest, false);

                    tx_ClaimRequest.TransType = "ClaimRequest";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "ClaimRequest",
                         Date = model.TransDate
                     }
                   );
                    tx_ClaimRequest.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_ClaimRequest.CreatedDate = dtModified;
                    tx_ClaimRequest.CreatedUser = model._UserId;
                    tx_ClaimRequest.ModifiedDate = dtModified;
                    tx_ClaimRequest.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_ClaimRequest);
                    keyValue = Id.ToString();

                    if (model.DetailExpenses_ != null)
                    {
                        foreach (var expense in model.DetailExpenses_.insertedRowValues)
                        {
                            Detail_Add(expense, Id, model._UserId);
                        }
                    }

                    if (model.DetailActivitys_ != null)
                    {
                        foreach (var activity in model.DetailActivitys_.insertedRowValues)
                        {
                            Detail_Add(activity, Id, model._UserId);
                        }
                    }

                    //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_ClaimRequest), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(ClaimRequestModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_ClaimRequest), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "before", typeof(Tx_ClaimRequest), "update", keyValue);


                    Tx_ClaimRequest tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)model.Id);

                    if (tx_ClaimRequest != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType", "IsReadyAdvanceExpense", "IsReadyAdvanceInventory" };
                        CopyProperty.CopyProperties(model, tx_ClaimRequest, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest.ModifiedDate = dtModified;
                        tx_ClaimRequest.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_ClaimRequest, tx_ClaimRequest.getModifiedColumns().Keys);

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
                                    ClaimRequest_ExpenseModel item = new ClaimRequest_ExpenseModel();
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
                                    ClaimRequest_ActivityModel item = new ClaimRequest_ActivityModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_ClaimRequest), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "add", keyValue);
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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_ClaimRequest), "post", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "before", typeof(Tx_ClaimRequest), "post", keyValue);

                    Tx_ClaimRequest tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)Id);

                    if (tx_ClaimRequest != null)
                    {
                        if (Approval.ApprovalProcedure(userId, "ClaimRequest", "Tx_ClaimRequest", keyValue, tx_ClaimRequest.DepartmentCode))
                        {
                            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                            tx_ClaimRequest.Status = "Posted";
                            tx_ClaimRequest.IsAfterPosted = "Y";
                            tx_ClaimRequest.ModifiedDate = dtModified;
                            tx_ClaimRequest.ModifiedUser = userId;

                            DbProvider.dbApp.Update(tx_ClaimRequest, tx_ClaimRequest.getModifiedColumns().Keys);
                        }


                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_ClaimRequest), "post", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "post", keyValue);

                    }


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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_ClaimRequest), "approve", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "before", typeof(Tx_ClaimRequest), "approve", keyValue);

                    Tx_ClaimRequest tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)Id);

                    if (tx_ClaimRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest.Status = "Approve";
                        tx_ClaimRequest.ApprovalUser = userId;
                        tx_ClaimRequest.ApprovalDate = dtModified;
                        tx_ClaimRequest.ModifiedDate = dtModified;
                        tx_ClaimRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_ClaimRequest, tx_ClaimRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_ClaimRequest), "approve", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "approve", keyValue);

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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_ClaimRequest), "reject", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "before", typeof(Tx_ClaimRequest), "reject", keyValue);


                    Tx_ClaimRequest tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)Id);

                    if (tx_ClaimRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest.Status = "Reject";
                        tx_ClaimRequest.ModifiedDate = dtModified;
                        tx_ClaimRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_ClaimRequest, tx_ClaimRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_ClaimRequest), "reject", keyValue);

                        SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "reject", keyValue);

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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_ClaimRequest), "cancel", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "before", typeof(Tx_ClaimRequest), "cancel", keyValue);


                    Tx_ClaimRequest tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)Id);

                    if (tx_ClaimRequest != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest.Status = "Cancel";
                        tx_ClaimRequest.ModifiedDate = dtModified;
                        tx_ClaimRequest.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_ClaimRequest, tx_ClaimRequest.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_ClaimRequest), "cancel", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "ClaimRequest", "after", typeof(Tx_ClaimRequest), "cancel", keyValue);

                    }


                    scope.Complete();

                }
            }
        }


        public ClaimRequestModel GetNewModel(int userId)
        {
            ClaimRequestModel model = new ClaimRequestModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft";
            model.DepartmentCode = GeneralGetList.GetUserDepartmentByUserId(userId);
            model.Outlet = GeneralGetList.GetUserOutletByUserId(userId);
            return model;
        }


        public ClaimRequestModel GetById(int userId, long id = 0)
        {
            ClaimRequestModel model = null;
            if (id != 0)
            {
                Tx_ClaimRequest tx_ClaimRequest;
                tx_ClaimRequest = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest>((Object)id);

                if (tx_ClaimRequest != null)
                {
                    model = new ClaimRequestModel();
                    CopyProperty.CopyProperties(tx_ClaimRequest, model, false);

                    model.ListExpense_ = this.GetClaimRequest_Expense(id);
                    model.ListActivity_ = this.GetClaimRequest_Activity(id);
                    model.ListAttachments_ = this.GetClaimRequest_Attachments(id);
                }
            }

            return model;
        }

        public List<ClaimRequest_ExpenseModel> GetClaimRequest_Expense(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimRequest_Expense T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<ClaimRequest_ExpenseModel>(sql);
        }

        public List<ClaimRequest_ActivityModel> GetClaimRequest_Activity(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_ClaimRequest_Activity T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<ClaimRequest_ActivityModel>(sql);
        }

        public List<ClaimRequest_AttachmentModel> GetClaimRequest_Attachments(long id = 0)
        {
            string ssql = "SELECT T0.Id, T0.DetId, T0.FileName  "
                            + " FROM Tx_ClaimRequest_Attachment T0 "
                            + " WHERE T0.Id=@Id";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<ClaimRequest_AttachmentModel>(sql);
        }

        public ClaimRequestModel NavFirst(int userId)
        {
            ClaimRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "ClaimRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_ClaimRequest T0   WHERE T0.TransType = 'ClaimRequest' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public ClaimRequestModel NavPrevious(int userId, long id = 0)
        {
            ClaimRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "ClaimRequest", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_ClaimRequest T0   WHERE T0.TransType = 'ClaimRequest' AND T0.Id<@Id ",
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

        public ClaimRequestModel NavNext(int userId, long id = 0)
        {
            ClaimRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "ClaimRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_ClaimRequest T0   WHERE T0.TransType = 'ClaimRequest' AND T0.Id>@Id ",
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

        public ClaimRequestModel NavLast(int userId)
        {
            ClaimRequestModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "ClaimRequest", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_ClaimRequest T0   WHERE T0.TransType = 'ClaimRequest' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Detail_Add(ClaimRequest_ExpenseModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_ClaimRequest_Expense tx_ClaimRequest_Expense = new Tx_ClaimRequest_Expense();

                    CopyProperty.CopyProperties(model, tx_ClaimRequest_Expense, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_ClaimRequest_Expense.Id = Id;
                    tx_ClaimRequest_Expense.CreatedDate = dtModified;
                    tx_ClaimRequest_Expense.CreatedUser = UserId;
                    tx_ClaimRequest_Expense.ModifiedDate = dtModified;
                    tx_ClaimRequest_Expense.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_ClaimRequest_Expense);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(ClaimRequest_ExpenseModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_ClaimRequest_Expense tx_ClaimRequest_Expense = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest_Expense>((Object)model.DetId);

                    if (tx_ClaimRequest_Expense != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_ClaimRequest_Expense, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest_Expense.ModifiedDate = dtModified;
                        tx_ClaimRequest_Expense.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_ClaimRequest_Expense, tx_ClaimRequest_Expense.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(ClaimRequest_ExpenseModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_ClaimRequest_Expense>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }


        //Detail Activity
        public long Detail_Add(ClaimRequest_ActivityModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_ClaimRequest_Activity tx_ClaimRequest_Activity = new Tx_ClaimRequest_Activity();

                    CopyProperty.CopyProperties(model, tx_ClaimRequest_Activity, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_ClaimRequest_Activity.Id = Id;
                    tx_ClaimRequest_Activity.CreatedDate = dtModified;
                    tx_ClaimRequest_Activity.CreatedUser = UserId;
                    tx_ClaimRequest_Activity.ModifiedDate = dtModified;
                    tx_ClaimRequest_Activity.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_ClaimRequest_Activity);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(ClaimRequest_ActivityModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_ClaimRequest_Activity tx_ClaimRequest_Activity = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest_Activity>((Object)model.DetId);

                    if (tx_ClaimRequest_Activity != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_ClaimRequest_Activity, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_ClaimRequest_Activity.ModifiedDate = dtModified;
                        tx_ClaimRequest_Activity.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_ClaimRequest_Activity, tx_ClaimRequest_Activity.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(ClaimRequest_ActivityModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_ClaimRequest_Activity>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

        //Detail Attachment
        public long Detail_Add(ClaimRequest_AttachmentModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    //##LockMantap:Bpk
                    //-------------------------------
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_ClaimRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_ClaimRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_ClaimRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                    sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                    DbProvider.dbApp.Execute(sqlLockRow);
                    //-------------------------------

                    Tx_ClaimRequest_Attachment Tx_ClaimRequest_Attachment = new Tx_ClaimRequest_Attachment();

                    CopyProperty.CopyProperties(model, Tx_ClaimRequest_Attachment, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    Tx_ClaimRequest_Attachment.CreatedDate = dtModified;
                    Tx_ClaimRequest_Attachment.CreatedUser = model._UserId;
                    Tx_ClaimRequest_Attachment.ModifiedDate = dtModified;
                    Tx_ClaimRequest_Attachment.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(Tx_ClaimRequest_Attachment);
                    keyValue = Id.ToString();

                    //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);


                    scope.Complete();
                }
            }

            return Id;

        }

        public long Detail_Add(List<ClaimRequest_AttachmentModel> ListModel)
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
                                    SELECT T0.Id FROM Tx_ClaimRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_ClaimRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_ClaimRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, ListModel[0].Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                    }

                    for (int i = 0; i < ListModel.Count; i++)
                    {
                        Tx_ClaimRequest_Attachment Tx_ClaimRequest_Attachment = new Tx_ClaimRequest_Attachment();
                        var model = ListModel[i];

                        CopyProperty.CopyProperties(model, Tx_ClaimRequest_Attachment, false);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        Tx_ClaimRequest_Attachment.CreatedDate = dtModified;
                        Tx_ClaimRequest_Attachment.CreatedUser = model._UserId;
                        Tx_ClaimRequest_Attachment.ModifiedDate = dtModified;
                        Tx_ClaimRequest_Attachment.ModifiedUser = model._UserId;

                        String keyValue;
                        Id = (long)DbProvider.dbApp.Insert(Tx_ClaimRequest_Attachment);
                        keyValue = Id.ToString();

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);
                    }

                    scope.Complete();
                }
            }

            return Id;

        }

        public int Detail_Delete(ClaimRequest_AttachmentModel model)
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
                                   SELECT T0.Id FROM Tx_ClaimRequest T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_ClaimRequest_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_ClaimRequest_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                        String keyValue = model.DetId.ToString();

                        //SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "before", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);

                        res = DbProvider.dbApp.Delete<Tx_ClaimRequest_Attachment>((Object)model.DetId);

                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "ClaimRequest", "after", typeof(Tx_ClaimRequest_Attachment), "add", keyValue);

                        scope.Complete();
                    }

                }
            }

            return res;
        }

        public ClaimRequest_AttachmentModel GetClaimRequest_AttachmentByKey(long detId = 0)
        {
            ClaimRequest_AttachmentModel model = null;
            if (detId != 0)
            {
                Tx_ClaimRequest_Attachment tx_ClaimRequest_Attachment;
                tx_ClaimRequest_Attachment = DbProvider.dbApp.SingleOrDefault<Tx_ClaimRequest_Attachment>((Object)detId);

                if (tx_ClaimRequest_Attachment != null)
                {
                    model = new ClaimRequest_AttachmentModel();
                    CopyProperty.CopyProperties(tx_ClaimRequest_Attachment, model, false);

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