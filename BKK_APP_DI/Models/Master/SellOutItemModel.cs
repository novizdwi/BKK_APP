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
using Models.Transaction.ClaimRequest;

namespace Models.Master.SellOutItem
{

    #region Models

    public static class SellOutItemGetList
    { 

    } 

    public class SellOutItemModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int Id { get; set; }         

        [Required(ErrorMessage = "required")]
        public string BpCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string BpName { get; set; }

        public List<SellOutItem_DetailModel> ListItem_ = new List<SellOutItem_DetailModel>();
        public SellOutItem_Details DetailItems_ { get; set; }
    }

    public class SellOutItem_DetailModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int Id { get; set; }

        public int DetId { get; set; }
        public string ItemCodeDist { get; set; }
        public string ItemNameDist { get; set; }
        public string ItemCodeSap { get; set; }
        public string ItemNameSap { get; set; }
    }

    public class SellOutItem_Details
    {
        public List<int> deletedRowKeys { get; set; }
        public List<SellOutItem_DetailModel> insertedRowValues { get; set; }
        public List<SellOutItem_DetailModel> modifiedRowValues { get; set; }
    }
    #endregion

    #region Services

    public class SellOutItemService : IMasterService<SellOutItemModel, int>
    {

        public void Add(SellOutItemModel model)
        {
            int Id = 0;

            if (model != null)
            {
                using (var scope = new TransactionScope())
                {


                    Tm_SellOutItem tm_SellOutItem = new Tm_SellOutItem();


                    CopyProperty.CopyProperties(model, tm_SellOutItem, false);

                    tm_SellOutItem.TransType = "SellOutItem";


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_SellOutItem.CreatedDate = dtModified;
                    tm_SellOutItem.CreatedUser = model._UserId;
                    tm_SellOutItem.ModifiedDate = dtModified;
                    tm_SellOutItem.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_SellOutItem);
                    keyValue = Id.ToString();

                    if (model.DetailItems_ != null)
                    {
                        foreach (var item in model.DetailItems_.insertedRowValues)
                        {
                            Detail_Add(item, Id, model._UserId);
                        }
                    }

                    SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_SellOutItem), "add", keyValue);


                    scope.Complete();
                }
            }
        }

        public void Update(SellOutItemModel model)
        {
            if (model != null)
            {
                using (var scope = new TransactionScope())
                {

                    string keyValue;
                    keyValue = model.Id.ToString();
                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_SellOutItem), "update", keyValue);

                    Tm_SellOutItem tm_SellOutItem = DbProvider.dbApp.SingleOrDefault<Tm_SellOutItem>((Object)model.Id);

                    if (tm_SellOutItem != null)
                    {
                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_SellOutItem, false, exceptColumns);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_SellOutItem.ModifiedDate = dtModified;
                        tm_SellOutItem.ModifiedUser = model._UserId;


                        DbProvider.dbApp.Update(tm_SellOutItem, tm_SellOutItem.getModifiedColumns().Keys);

                        if (model.DetailItems_ != null)
                        {
                            if (model.DetailItems_.insertedRowValues != null)
                            {
                                foreach (var item in model.DetailItems_.insertedRowValues)
                                {
                                    Detail_Add(item, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailItems_.modifiedRowValues != null)
                            {
                                foreach (var item in model.DetailItems_.modifiedRowValues)
                                {
                                    Detail_Update(item, model._UserId);
                                }
                            }

                            if (model.DetailItems_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailItems_.deletedRowKeys)
                                {
                                    SellOutItem_DetailModel item = new SellOutItem_DetailModel();
                                    item.DetId = detId;
                                    Detail_Delete(item);
                                }
                            }
                        }

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_SellOutItem), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Delete(SellOutItemModel model)
        {
            if (model != null)
            {
                DeleteById(model._UserId,model.Id);
            }
        }

        public void DeleteById(int UserId, int id = 0)
        {
            if (id != 0)
            {
                using (var scope = new TransactionScope())
                {

                    string keyValue = id.ToString();
                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_SellOutItem), "delete", keyValue);

                    DbProvider.dbApp.Delete<Tm_SellOutItem>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_SellOutItem), "delete", keyValue);

                    scope.Complete();
                }

            }
        }

        public SellOutItemModel GetNewModel()
        {
            SellOutItemModel model = new SellOutItemModel();
            return model;
        }

        public SellOutItemModel GetById(int id = 0)
        {
            SellOutItemModel model = null;
            if (id != 0)
            {

                Tm_SellOutItem tm_SellOutItem;
                tm_SellOutItem = DbProvider.dbApp.SingleOrDefault<Tm_SellOutItem>((Object)id);

                if (tm_SellOutItem != null)
                {
                    model = new SellOutItemModel();
                    CopyProperty.CopyProperties(tm_SellOutItem, model, false);

                    model.ListItem_ = this.GetSellOutItem_Detail(id);
                }
            }

            return model;
        }

        public List<SellOutItem_DetailModel> GetSellOutItem_Detail(long id = 0)
        {
            var sql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.* FROM Tm_SellOutItem_Detail T0 WHERE T0.Id=@Id ",
                     new
                     {
                         Id = id
                     }
                   );
            return DbProvider.dbApp.Fetch<SellOutItem_DetailModel>(sql);
        }

        public SellOutItemModel NavFirst()
        {
            SellOutItemModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_SellOutItem T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public SellOutItemModel NavPrevious(int id = 0)
        {
            SellOutItemModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_SellOutItem T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);


            if (Id != null)
            {
                model = this.GetById(Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = this.NavFirst();
            }

            return model;
        }

        public SellOutItemModel NavNext(int id = 0)
        {
            SellOutItemModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_SellOutItem T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            if (Id != null)
            {
                model = this.GetById(Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = model = this.NavLast();
            }


            return model;

        }

        public SellOutItemModel NavLast()
        {
            SellOutItemModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_SellOutItem T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public long Detail_Add(SellOutItem_DetailModel model, int Id, int UserId)
        {
            int DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_SellOutItem_Detail tm_SellOutItem_Detail = new Tm_SellOutItem_Detail();

                    CopyProperty.CopyProperties(model, tm_SellOutItem_Detail, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_SellOutItem_Detail.Id = Id;
                    tm_SellOutItem_Detail.CreatedDate = dtModified;
                    tm_SellOutItem_Detail.CreatedUser = UserId;
                    tm_SellOutItem_Detail.ModifiedDate = dtModified;
                    tm_SellOutItem_Detail.ModifiedUser = UserId;


                    DetId = (int)DbProvider.dbApp.Insert(tm_SellOutItem_Detail);
                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(SellOutItem_DetailModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_SellOutItem_Detail tm_SellOutItem_Detail = DbProvider.dbApp.SingleOrDefault<Tm_SellOutItem_Detail>((Object)model.DetId);

                    if (tm_SellOutItem_Detail != null)
                    {


                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tm_SellOutItem_Detail, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_SellOutItem_Detail.ModifiedDate = dtModified;
                        tm_SellOutItem_Detail.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tm_SellOutItem_Detail, tm_SellOutItem_Detail.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(SellOutItem_DetailModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_SellOutItem_Detail>((Object)model.DetId);



                        scope.Complete();
                    }

                }
            }
        }

    }

    #endregion

}