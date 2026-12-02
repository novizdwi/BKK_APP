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


using DevExpress.Web.Mvc;
using DevExpress.Web.ASPxGridView;

namespace Models.Setting.GeneralSetting
{

    #region Models


    public static class GeneralSettingGetList
    { 

    }

    public class GeneralSettingModel
    {


        public int _UserId { get; set; }

        public int Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public int? ChangePassDays { get; set; }

        //[Required(ErrorMessage = "required")]
        public string WhsCodeInTransit { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CustomerCodeRetail { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CustomerNameRetail { get; set; }

        public List<GeneralSetting_CoaModel> ListCoas_ = new List<GeneralSetting_CoaModel>();
        public GeneralSetting_Coas DetailCoas_ { get; set; }

        public List<GeneralSetting_InventoryModel> ListInventorys_ = new List<GeneralSetting_InventoryModel>();
        public GeneralSetting_Inventorys DetailInventorys_ { get; set; }

    }

    public class GeneralSetting_CoaModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string SortCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Code { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Name { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CoaCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CoaName { get; set; }
        public int? CFWId { get; set; }
        public string CfwRlvnt { get; set; }

    }


    public class GeneralSetting_Coas
    {
        public List<long> deletedRowKeys { get; set; }
        public List<GeneralSetting_CoaModel> insertedRowValues { get; set; }
        public List<GeneralSetting_CoaModel> modifiedRowValues { get; set; }
    }

    public class GeneralSetting_InventoryModel
    {

        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public long Id { get; set; }

        //[Required(ErrorMessage = "required")]
        public string SortCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Code { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Name { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CoaCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CoaName { get; set; }
        public int? CFWId { get; set; }
        public string CfwRlvnt { get; set; }

    }


    public class GeneralSetting_Inventorys
    {
        public List<long> deletedRowKeys { get; set; }
        public List<GeneralSetting_InventoryModel> insertedRowValues { get; set; }
        public List<GeneralSetting_InventoryModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class GeneralSettingService
    {

        public void Update(GeneralSettingModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    Tm_GeneralSetting tm_GeneralSetting = DbProvider.dbApp.SingleOrDefault<Tm_GeneralSetting>("SELECT TOP 1 * FROM Tm_GeneralSetting ");

                    if (tm_GeneralSetting != null)
                    {

                        String keyValue;
                        keyValue = model.Id.ToString();

                        SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_GeneralSetting), "update", keyValue);

                        var exceptColumns = new string[] { "Id" };
                        CopyProperty.CopyProperties(model, tm_GeneralSetting, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_GeneralSetting.ModifiedDate = dtModified;
                        tm_GeneralSetting.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_GeneralSetting, tm_GeneralSetting.getModifiedColumns().Keys);


                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_GeneralSetting), "update", keyValue);
                    }
                    else
                    {

                        tm_GeneralSetting = new Tm_GeneralSetting();

                        CopyProperty.CopyProperties(model, tm_GeneralSetting, false);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_GeneralSetting.CreatedDate = dtModified;
                        tm_GeneralSetting.CreatedUser = model._UserId;
                        tm_GeneralSetting.ModifiedDate = dtModified;
                        tm_GeneralSetting.ModifiedUser = model._UserId;

                        String keyValue;
                        int Id = (int)DbProvider.dbApp.Insert(tm_GeneralSetting);

                        keyValue = Id.ToString();

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_GeneralSetting), "add", keyValue);

                        model.Id = Id;
                    }



                    if (model.DetailCoas_ != null)
                    {
                        if (model.DetailCoas_.insertedRowValues != null)
                        {
                            foreach (var coa in model.DetailCoas_.insertedRowValues)
                            {
                                Detail_Add(coa, model._UserId);
                            }
                        }


                        if (model.DetailCoas_.modifiedRowValues != null)
                        {
                            foreach (var coa in model.DetailCoas_.modifiedRowValues)
                            {
                                Detail_Update(coa, model._UserId);
                            }
                        }

                        if (model.DetailCoas_.deletedRowKeys != null)
                        {
                            foreach (var id in model.DetailCoas_.deletedRowKeys)
                            {
                                GeneralSetting_CoaModel coa = new GeneralSetting_CoaModel();
                                coa.Id = id;
                                Detail_Delete(coa);
                            }
                        }
                    }

                    if (model.DetailInventorys_ != null)
                    {
                        if (model.DetailInventorys_.insertedRowValues != null)
                        {
                            foreach (var coa in model.DetailInventorys_.insertedRowValues)
                            {
                                Detail_Add(coa, model._UserId);
                            }
                        }


                        if (model.DetailInventorys_.modifiedRowValues != null)
                        {
                            foreach (var coa in model.DetailInventorys_.modifiedRowValues)
                            {
                                Detail_Update(coa, model._UserId);
                            }
                        }

                        if (model.DetailInventorys_.deletedRowKeys != null)
                        {
                            foreach (var id in model.DetailInventorys_.deletedRowKeys)
                            {
                                GeneralSetting_InventoryModel coa = new GeneralSetting_InventoryModel();
                                coa.Id = id;
                                Detail_Delete(coa);
                            }
                        }
                    }


                    scope.Complete();

                }

            }
        }


        public GeneralSettingModel GetNewModel()
        {
            GeneralSettingModel model = new GeneralSettingModel();

            return model;
        }

        public GeneralSettingModel GetById(int id = 0)
        {
            GeneralSettingModel model = null;



            Tm_GeneralSetting tm_GeneralSetting = DbProvider.dbApp.SingleOrDefault<Tm_GeneralSetting>("SELECT TOP 1 * FROM Tm_GeneralSetting ");

            if (tm_GeneralSetting != null)
            {
                model = new GeneralSettingModel();
                CopyProperty.CopyProperties(tm_GeneralSetting, model, false);


                model.ListCoas_ = this.GeneralSetting_Coas();
                model.ListInventorys_ = this.GeneralSetting_Inventorys();
                 
            }
            else
            {
                model = GetNewModel();
            }

            return model;
        }

        //-------------------------------------
        //Detail  GeneralSetting_CoaModel
        //-------------------------------------
        public List<GeneralSetting_CoaModel> GeneralSetting_Coas()
        {
            var sql = PetaPoco.Sql.Builder
                .Append("SELECT T0.*  ")
                .Append("FROM [Tm_GeneralSetting_Coa] T0 ")
                .Append("ORDER BY T0.SortCode "
            );

            return DbProvider.dbApp.Fetch<GeneralSetting_CoaModel>(sql);
        }



        //---------------------------------------
        //GeneralSetting_CoaModel
        //--------------------------------------- 
        public long Detail_Add(GeneralSetting_CoaModel model, int UserId)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_GeneralSetting_Coa tm_GeneralSetting_Coa = new Tm_GeneralSetting_Coa();

                    CopyProperty.CopyProperties(model, tm_GeneralSetting_Coa, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_GeneralSetting_Coa.CreatedDate = dtModified;
                    tm_GeneralSetting_Coa.CreatedUser = model._UserId;
                    tm_GeneralSetting_Coa.ModifiedDate = dtModified;
                    tm_GeneralSetting_Coa.ModifiedUser = model._UserId;

                    Id = (long)DbProvider.dbApp.Insert(tm_GeneralSetting_Coa);


                    scope.Complete();
                }
            }

            return Id;

        }

        public void Detail_Update(GeneralSetting_CoaModel model, int UserId)
        {

            if (model != null)
            {

                Tm_GeneralSetting_Coa tm_GeneralSetting_Coa = DbProvider.dbApp.SingleOrDefault<Tm_GeneralSetting_Coa>((Object)model.Id);

                if (tm_GeneralSetting_Coa != null)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        var exceptColumns = new string[] { "Id", "SortCode", "Code", "Name" };
                        CopyProperty.CopyProperties(model, tm_GeneralSetting_Coa, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_GeneralSetting_Coa.ModifiedDate = dtModified;

                        DbProvider.dbApp.Update(tm_GeneralSetting_Coa, tm_GeneralSetting_Coa.getModifiedColumns().Keys);


                        scope.Complete();

                    }

                }
            }
        }

        public void Detail_Delete(GeneralSetting_CoaModel model)
        {
            long Id = 0;
            if (model != null)
            {
                Id = model.Id;
                if (Id != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_GeneralSetting_Coa>((Object)Id);

                        scope.Complete();
                    }

                }
            }
        }

        //---------------------------------------
        //GeneralSetting_InventoryModel
        //--------------------------------------- 
        public List<GeneralSetting_InventoryModel> GeneralSetting_Inventorys()
        {
            var sql = PetaPoco.Sql.Builder
                .Append("SELECT T0.*  ")
                .Append("FROM [Tm_GeneralSetting_Inventory] T0 ")
                .Append("ORDER BY T0.SortCode "
            );

            return DbProvider.dbApp.Fetch<GeneralSetting_InventoryModel>(sql);
        }

        public long Detail_Add(GeneralSetting_InventoryModel model, int UserId)
        {
            long Id = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_GeneralSetting_Inventory tm_GeneralSetting_Inventory = new Tm_GeneralSetting_Inventory();

                    CopyProperty.CopyProperties(model, tm_GeneralSetting_Inventory, false);


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_GeneralSetting_Inventory.CreatedDate = dtModified;
                    tm_GeneralSetting_Inventory.CreatedUser = model._UserId;
                    tm_GeneralSetting_Inventory.ModifiedDate = dtModified;
                    tm_GeneralSetting_Inventory.ModifiedUser = model._UserId;

                    Id = (long)DbProvider.dbApp.Insert(tm_GeneralSetting_Inventory);


                    scope.Complete();
                }
            }

            return Id;

        }

        public void Detail_Update(GeneralSetting_InventoryModel model, int UserId)
        {

            if (model != null)
            {

                Tm_GeneralSetting_Inventory tm_GeneralSetting_Inventory = DbProvider.dbApp.SingleOrDefault<Tm_GeneralSetting_Inventory>((Object)model.Id);

                if (tm_GeneralSetting_Inventory != null)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        var exceptColumns = new string[] { "Id", "SortCode", "Code", "Name" };
                        CopyProperty.CopyProperties(model, tm_GeneralSetting_Inventory, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_GeneralSetting_Inventory.ModifiedDate = dtModified;

                        DbProvider.dbApp.Update(tm_GeneralSetting_Inventory, tm_GeneralSetting_Inventory.getModifiedColumns().Keys);


                        scope.Complete();

                    }

                }
            }
        }

        public void Detail_Delete(GeneralSetting_InventoryModel model)
        {
            long Id = 0;
            if (model != null)
            {
                Id = model.Id;
                if (Id != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_GeneralSetting_Inventory>((Object)Id);

                        scope.Complete();
                    }

                }
            }
        }


    }


    #endregion

}