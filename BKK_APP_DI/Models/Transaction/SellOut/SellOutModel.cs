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

namespace Models.Transaction.SellOut
{

    #region Models


    public class SellOutModel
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
        public string IsReadyClaimItem { get; set; }

        //[Required(ErrorMessage = "required")]
        //public string IsReadyAdvanceInventory { get; set; }
        [Required(ErrorMessage = "required")]
        public string DepartmentCode { get; set; }
        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string TransNo { get; set; }

        [Required(ErrorMessage = "required")]
        public DateTime? TransDate { get; set; }

        public string Status { get; set; }
        public string ApprovalStatus { get; set; }

        [Required(ErrorMessage = "required")]
        public string BpCode { get; set; }
        public string BpName { get; set; }



        public List<SellOut_ItemModel> ListItem_ = new List<SellOut_ItemModel>();
        public SellOut_Items DetailItems_ { get; set; }

        public List<SellOut_AttachmentModel> ListAttachments_ = new List<SellOut_AttachmentModel>();

    }

    public class SellOut_ItemModel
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
        public string CustId { get; set; }
        public string CustName { get; set; }
        public string CustArea { get; set; }
        public string CustTerritory { get; set; }
        public string CustAddress { get; set; }
        public string CustGroup { get; set; }
        public DateTime? CustDate { get; set; }
        public int? CustMonth { get; set; }
        public int? CustYear { get; set; }
        public string Branch { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal? SalesQty { get; set; }
        public string Uom { get; set; }
        public decimal? SalesValGrossExPpn { get; set; }
        public decimal? SalesValGrossInPpn { get; set; }
        public decimal? Discount { get; set; }
        public decimal? SalesNetExPpn { get; set; }
        public decimal? SalesNetInPpn { get; set; }
        public long? AttachDetId { get; set; }
        public string ChannelGrp { get; set; }
    }

    public class ServiceResult
    {
        public bool Error { get; set; }
        public string ErrorMessage { get; set; }
        public List<SellOut_ItemModel> Data { get; set; }
    }

    public class SellOut_Items
    {
        public List<long> deletedRowKeys { get; set; }
        public List<SellOut_ItemModel> insertedRowValues { get; set; }
        public List<SellOut_ItemModel> modifiedRowValues { get; set; }
    }

    public class SellOut_AttachmentModel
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

    public class SellOutService
    {

        public long Add(SellOutModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tx_SellOut tx_SellOut = new Tx_SellOut();

                    CopyProperty.CopyProperties(model, tx_SellOut, false);

                    tx_SellOut.TransType = "SellOut";


                    var ssql = PetaPoco.Sql.Builder
                     .Append(";EXEC [SpSysGetNumbering] @UserId, @Code, @Date ",
                     new
                     {
                         UserId = model._UserId,
                         Code = "SellOut",
                         Date = model.TransDate
                     }
                   );
                    tx_SellOut.TransNo = DbProvider.dbApp.ExecuteScalar<string>(ssql);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tx_SellOut.CreatedDate = dtModified;
                    tx_SellOut.CreatedUser = model._UserId;
                    tx_SellOut.ModifiedDate = dtModified;
                    tx_SellOut.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(tx_SellOut);
                    keyValue = Id.ToString();

                    if (model.DetailItems_ != null)
                    {
                        foreach (var expense in model.DetailItems_.insertedRowValues)
                        {
                            Detail_Add(expense, Id, model._UserId);
                        }
                    }


                    SpNotif.SpSysControllerTransNotif(model._UserId, "SellOut", "after", typeof(Tx_SellOut), "add", keyValue);
                    //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SellOut), "add", keyValue);

                    scope.Complete();
                }

            }

            return Id;

        }

        public void Update(SellOutModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    //SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_SellOut), "update", keyValue);
                    SpNotif.SpSysControllerTransNotif(model._UserId, "SellOut", "before", typeof(Tx_SellOut), "update", keyValue);


                    Tx_SellOut tx_SellOut = DbProvider.dbApp.SingleOrDefault<Tx_SellOut>((Object)model.Id);

                    if (tx_SellOut != null)
                    {


                        var exceptColumns = new string[] { "Id", "TransNo", "TransType", "IsReadyAdvanceItem", "IsReadyAdvanceInventory" };
                        CopyProperty.CopyProperties(model, tx_SellOut, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SellOut.ModifiedDate = dtModified;
                        tx_SellOut.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tx_SellOut, tx_SellOut.getModifiedColumns().Keys);

                        if (model.DetailItems_ != null)
                        {
                            if (model.DetailItems_.insertedRowValues != null)
                            {
                                foreach (var expense in model.DetailItems_.insertedRowValues)
                                {
                                    Detail_Add(expense, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailItems_.modifiedRowValues != null)
                            {
                                foreach (var expense in model.DetailItems_.modifiedRowValues)
                                {
                                    Detail_Update(expense, model._UserId);
                                }
                            }

                            if (model.DetailItems_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailItems_.deletedRowKeys)
                                {
                                    SellOut_ItemModel item = new SellOut_ItemModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }



                        //SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SellOut), "update", keyValue);
                        SpNotif.SpSysControllerTransNotif(model._UserId, "SellOut", "after", typeof(Tx_SellOut), "update", keyValue);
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

                    //SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SellOut), "post", keyValue);
                    SpNotif.SpSysControllerTransNotif(userId, "SellOut", "before", typeof(Tx_SellOut), "post", keyValue);


                    Tx_SellOut tx_SellOut = DbProvider.dbApp.SingleOrDefault<Tx_SellOut>((Object)Id);

                    if (tx_SellOut != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SellOut.Status = "Posted";
                        tx_SellOut.IsAfterPosted = "Y";
                        tx_SellOut.ModifiedDate = dtModified;
                        tx_SellOut.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SellOut, tx_SellOut.getModifiedColumns().Keys);

                        //SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SellOut), "post", keyValue);
                        SpNotif.SpSysControllerTransNotif(userId, "SellOut", "after", typeof(Tx_SellOut), "post", keyValue);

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

                    SpNotif.SpSysTransNotif(userId, "before", typeof(Tx_SellOut), "cancel", keyValue);


                    Tx_SellOut tx_SellOut = DbProvider.dbApp.SingleOrDefault<Tx_SellOut>((Object)Id);

                    if (tx_SellOut != null)
                    {
                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SellOut.Status = "Cancel";
                        tx_SellOut.ModifiedDate = dtModified;
                        tx_SellOut.ModifiedUser = userId;

                        DbProvider.dbApp.Update(tx_SellOut, tx_SellOut.getModifiedColumns().Keys);

                        SpNotif.SpSysTransNotif(userId, "after", typeof(Tx_SellOut), "cancel", keyValue);

                    }


                    scope.Complete();

                }
            }
        }


        public SellOutModel GetNewModel(int userId)
        {
            SellOutModel model = new SellOutModel();
            model.TransDate = DateTime.Now.Date;
            model.Status = "Draft";
            model.DepartmentCode = GeneralGetList.GetUserDepartmentByUserId(userId);
            return model;
        }


        public SellOutModel GetById(int userId, long id = 0)
        {
            SellOutModel model = null;
            if (id != 0)
            {
                Tx_SellOut tx_SellOut;
                tx_SellOut = DbProvider.dbApp.SingleOrDefault<Tx_SellOut>((Object)id);

                if (tx_SellOut != null)
                {
                    model = new SellOutModel();
                    CopyProperty.CopyProperties(tx_SellOut, model, false);

                    model.ListItem_ = this.GetSellOut_Item(id);
                    model.ListAttachments_ = this.GetSellOut_Attachments(id);
                }
            }

            return model;
        }

        public List<SellOut_ItemModel> GetSellOut_Item(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tx_SellOut_Item T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SellOut_ItemModel>(sql);
        }

     

        public SellOutModel NavFirst(int userId)
        {
            SellOutModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SellOut", "T0");
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.* FROM Tx_SellOut T0   WHERE T0.TransType = 'SellOut' ")
                  .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id ASC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);

            return model;
        }

        public SellOutModel NavPrevious(int userId, long id = 0)
        {
            SellOutModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SellOut", "T0");

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SellOut T0   WHERE T0.TransType = 'SellOut' AND T0.Id<@Id ",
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

        public SellOutModel NavNext(int userId, long id = 0)
        {
            SellOutModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SellOut", "T0");
            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT TOP 1 T0.* FROM Tx_SellOut T0   WHERE T0.TransType = 'SellOut' AND T0.Id>@Id ",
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

        public SellOutModel NavLast(int userId)
        {
            SellOutModel model = null;
            Sql formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SellOut", "T0");
            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.* FROM Tx_SellOut T0   WHERE T0.TransType = 'SellOut' ")
                 .Append(formAuthorizeSqlWhere)
                      .Append(" ORDER BY T0.Id DESC ");

            long? Id = DbProvider.dbApp.ExecuteScalar<long?>(ssql);
            model = this.GetById(userId, Id.HasValue ? Id.Value : 0);
            return model;
        }

        public long Detail_Add(SellOut_ItemModel model, long Id, int UserId)
        {
            long DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SellOut_Item tx_SellOut_Item = new Tx_SellOut_Item();

                    CopyProperty.CopyProperties(model, tx_SellOut_Item, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tx_SellOut_Item.Id = Id;
                    tx_SellOut_Item.CreatedDate = dtModified;
                    tx_SellOut_Item.CreatedUser = UserId;
                    tx_SellOut_Item.ModifiedDate = dtModified;
                    tx_SellOut_Item.ModifiedUser = UserId;


                    DetId = (long)DbProvider.dbApp.Insert(tx_SellOut_Item);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SellOut_ItemModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tx_SellOut_Item tx_SellOut_Item = DbProvider.dbApp.SingleOrDefault<Tx_SellOut_Item>((Object)model.DetId);

                    if (tx_SellOut_Item != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tx_SellOut_Item, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tx_SellOut_Item.ModifiedDate = dtModified;
                        tx_SellOut_Item.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tx_SellOut_Item, tx_SellOut_Item.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SellOut_ItemModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tx_SellOut_Item>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

        //Detail Attachment
        public long Detail_Add(SellOut_AttachmentModel model)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    //##LockMantap:Bpk
                    //-------------------------------
                    string sqlLockRow = @"
                                    SELECT T0.Id FROM Tx_SellOut T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SellOut_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SellOut_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                    sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                    DbProvider.dbApp.Execute(sqlLockRow);
                    //-------------------------------

                    Tx_SellOut_Attachment Tx_SellOut_Attachment = new Tx_SellOut_Attachment();

                    CopyProperty.CopyProperties(model, Tx_SellOut_Attachment, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    Tx_SellOut_Attachment.CreatedDate = dtModified;
                    Tx_SellOut_Attachment.CreatedUser = model._UserId;
                    Tx_SellOut_Attachment.ModifiedDate = dtModified;
                    Tx_SellOut_Attachment.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (long)DbProvider.dbApp.Insert(Tx_SellOut_Attachment);
                    keyValue = Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SellOut_Attachment), "add", keyValue);


                    scope.Complete();
                }
            }

            return Id;

        }

        public long Detail_Add(List<SellOut_AttachmentModel> ListModel)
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
                                    SELECT T0.Id FROM Tx_SellOut T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SellOut_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SellOut_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, ListModel[0].Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                    }

                    for (int i = 0; i < ListModel.Count; i++)
                    {
                        Tx_SellOut_Attachment Tx_SellOut_Attachment = new Tx_SellOut_Attachment();
                        var model = ListModel[i];

                        CopyProperty.CopyProperties(model, Tx_SellOut_Attachment, false);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        Tx_SellOut_Attachment.CreatedDate = dtModified;
                        Tx_SellOut_Attachment.CreatedUser = model._UserId;
                        Tx_SellOut_Attachment.ModifiedDate = dtModified;
                        Tx_SellOut_Attachment.ModifiedUser = model._UserId;

                        String keyValue;
                        Id = (long)DbProvider.dbApp.Insert(Tx_SellOut_Attachment);
                        keyValue = Id.ToString();

                        SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SellOut_Attachment), "add", keyValue);
                    }

                    scope.Complete();
                }
            }

            return Id;

        }


        public int Detail_Delete(SellOut_AttachmentModel model)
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
                                   SELECT T0.Id FROM Tx_SellOut T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.Id={0}  ; 
                                    SELECT T0.Id FROM Tx_SellOut_Attachment T0 WITH(UPDLOCK,HOLDLOCK  ) WHERE T0.DetId IN (SELECT T0_.DetId FROM Tx_SellOut_Attachment T0_ WHERE T0_.Id={0})   ; 
                                    ";

                        sqlLockRow = string.Format(sqlLockRow, model.Id.ToString());
                        DbProvider.dbApp.Execute(sqlLockRow);
                        //-------------------------------

                        String keyValue = model.DetId.ToString();
                        SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tx_SellOut_Attachment), "delete", keyValue);

                        var tx_SellOut_Attachment = new Tx_SellOut_Attachment();
                        tx_SellOut_Attachment = DbProvider.dbApp.SingleOrDefault<Tx_SellOut_Attachment>((Object)model.DetId);

                        res = DbProvider.dbApp.Delete<Tx_SellOut_Attachment>((Object)model.DetId);

                        if (res != 0)
                        {   
                            if (tx_SellOut_Attachment != null)
                            {
                                var attachDetId = tx_SellOut_Attachment.DetId;

                                var ssql = PetaPoco.Sql.Builder
                                           .Append("DELETE FROM Tx_SellOut_Item WHERE AttachDetId = @AttachDetId ",
                                           new
                                           {
                                               AttachDetId = attachDetId
                                           });

                                DbProvider.dbApp.Execute(ssql);
                            }
                        }

                        SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tx_SellOut_Attachment), "delete", keyValue);

                        scope.Complete();
                    }

                }
            }

            return res;
        }

        public SellOut_AttachmentModel GetSellOut_AttachmentByKey(long detId = 0)
        {
            SellOut_AttachmentModel model = null;
            if (detId != 0)
            {
                Tx_SellOut_Attachment tx_SellOut_Attachment;
                tx_SellOut_Attachment = DbProvider.dbApp.SingleOrDefault<Tx_SellOut_Attachment>((Object)detId);

                if (tx_SellOut_Attachment != null)
                {
                    model = new SellOut_AttachmentModel();
                    CopyProperty.CopyProperties(tx_SellOut_Attachment, model, false);

                }
            }

            return model;
        }


        public List<SellOut_AttachmentModel> GetSellOut_Attachments(long id = 0)
        {
            string ssql = "SELECT T0.Id, T0.DetId, T0.FileName  "
                            + " FROM Tx_SellOut_Attachment T0 "
                            + " WHERE T0.Id=@Id";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<SellOut_AttachmentModel>(sql);
        }

        public int InsertItemFromTemplate(long Id, List<SellOut_ItemModel> ListItem)
        {
            int UserId = (int)HttpContext.Current.Session["userId"];
            int inserted = 0;

            if (ListItem == null || ListItem.Count == 0) return 0;

            using (var scope = DbProvider.dbApp.GetTransaction())
            {
                // Kunci yang sudah ada di Tx_SellOut_Item: AttachDetId + CustId + ItemCode
                var existing = DbProvider.dbApp.Fetch<Tx_SellOut_Item>(
                    PetaPoco.Sql.Builder.Append(
                        "SELECT T0.* FROM Tx_SellOut_Item T0 WHERE T0.Id=@Id AND T0.AttachDetId IS NOT NULL",
                        new { Id = Id }));

                var existingKeys = new HashSet<string>(
                    existing.Select(x => ItemKey(x.AttachDetId, x.CustId, x.ItemCode)));

                DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                foreach (var model in ListItem)
                {
                    if (existingKeys.Contains(ItemKey(model.AttachDetId, model.CustId, model.ItemCode)))
                        continue;   // sudah pernah diinsert

                    Tx_SellOut_Item tx = new Tx_SellOut_Item();
                    CopyProperty.CopyProperties(model, tx, false);

                    tx.Id = Id;
                    tx.CreatedDate = dtModified;
                    tx.CreatedUser = UserId;
                    tx.ModifiedDate = dtModified;
                    tx.ModifiedUser = UserId;

                    DbProvider.dbApp.Insert(tx);
                    inserted++;
                }

                scope.Complete();
            }

            return inserted;
        }

        private static string ItemKey(object attachDetId, string custId, string itemCode)
        {
            return string.Format("{0}|{1}|{2}",
                attachDetId,
                (custId ?? "").Trim().ToUpperInvariant(),
                (itemCode ?? "").Trim().ToUpperInvariant());
        }

    }

    #endregion

}