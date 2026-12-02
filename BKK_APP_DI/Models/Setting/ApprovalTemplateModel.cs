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

using DevExpress.Web.ASPxTreeView;
using System.IO;
using Models._Utils;
using Models._PetaPoco;

namespace Models.Setting.ApprovalTemplate
{

    #region Models


    public static class ApprovalTemplateGetList
    {

    }

    public class ApprovalTemplateModel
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
        public string TemplateName { get; set; }

        [Required(ErrorMessage = "required")]
        public string ObjectCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public int? EmailTemplateId { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsAlways { get; set; }

        [Required(ErrorMessage = "required")]
        public string OriginatorType { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsActive { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Sql { get; set; }

        public List<ApprovalTemplate_UserModel> ListUsers_ = new List<ApprovalTemplate_UserModel>();

        public List<ApprovalTemplate_RoleModel> ListRoles_ = new List<ApprovalTemplate_RoleModel>();

        public List<ApprovalTemplate_StageModel> ListStages_ = new List<ApprovalTemplate_StageModel>();

        public string[] UserTicks_ { get; set; }

        public string[] RoleTicks_ { get; set; }

        public ApprovalTemplate_Stages DetailStages_ { get; set; }



    }

    public class ApprovalTemplate_UserModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int? Id { get; set; }

        public int? DetId { get; set; }

        public string IsTick { get; set; }

        public int UserId { get; set; }

        public string UserName_ { get; set; }


    }

    public class ApprovalTemplate_RoleModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int? Id { get; set; }

        public int? DetId { get; set; }

        public string IsTick { get; set; }

        public int? RoleId { get; set; }

        public string RoleName_ { get; set; }
    }

    public class ApprovalTemplate_StageModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int? Id { get; set; }

        public int? DetId { get; set; }

        public int? StageId { get; set; }

        public string SortCode { get; set; }

        public string OnlyDivision { get; set; }
        public string OnlyDepartment { get; set; }
        public string SendEmail { get; set; }
    }

    public class ApprovalTemplate_Stages
    {
        public List<int> deletedRowKeys { get; set; }
        public List<ApprovalTemplate_StageModel> insertedRowValues { get; set; }
        public List<ApprovalTemplate_StageModel> modifiedRowValues { get; set; }
    }

    #endregion

    #region Services

    public class ApprovalTemplateService
    {

        public List<ApprovalTemplate_UserModel> GetApprovalTemplate_Users(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS UserId,T0.UserName AS UserName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_User T0 "
                            + " LEFT JOIN Tm_ApprovalTemplate_User T1 ON T0.Id=T1.UserId  AND T1.Id=@Id "
                            + " ORDER BY T0.[UserName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<ApprovalTemplate_UserModel>(sql);
        }

        public List<ApprovalTemplate_RoleModel> GetApprovalTemplate_Roles(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS RoleId,T0.RoleName AS RoleName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_Role T0 "
                            + " LEFT JOIN Tm_ApprovalTemplate_Role T1 ON T0.Id=T1.RoleId  AND T1.Id=@Id "
                            + " ORDER BY T0.[RoleName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<ApprovalTemplate_RoleModel>(sql);
        }

        public List<ApprovalTemplate_StageModel> GetApprovalTemplate_Stages(int id = 0)
        {
            string ssql = "SELECT T0.* FROM Tm_ApprovalTemplate_Stage T0 WHERE T0.Id=@Id ORDER BY T0.Step, T0.DetId ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<ApprovalTemplate_StageModel>(sql);
        }

        public void Add(ApprovalTemplateModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    int Id = 0;

                    Tm_ApprovalTemplate tm_ApprovalTemplate = new Tm_ApprovalTemplate();

                    CopyProperty.CopyProperties(model, tm_ApprovalTemplate, false);

                    tm_ApprovalTemplate.TransType = "ApprovalTemplate";



                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_ApprovalTemplate.CreatedDate = dtModified;
                    tm_ApprovalTemplate.CreatedUser = model._UserId;
                    tm_ApprovalTemplate.ModifiedDate = dtModified;
                    tm_ApprovalTemplate.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_ApprovalTemplate);
                    keyValue = Id.ToString();

                    Detail_User(model, Id);
                    Detail_Role(model, Id);

                    if (model.DetailStages_ != null)
                    {
                        foreach (var stage in model.DetailStages_.insertedRowValues)
                        {
                            Detail_Add(stage, Id, model._UserId);
                        }
                    }

                    string ssql = @"UPDATE T0 
                                    SET T0.Step= T1.Step
                                    FROM Tm_ApprovalTemplate_Stage T0 
                                    INNER JOIN (
	                                    SELECT  ROW_NUMBER() OVER ( ORDER BY T1.SortCode, T1.DetId) AS Step, T1.DetId
	                                    FROM Tm_ApprovalTemplate T0
	                                    INNER JOIN Tm_ApprovalTemplate_Stage T1 ON T0.Id=T1.Id
	                                    WHERE T0.Id=@1
                                    ) T1 ON T0.DetId=T1.DetId
                                    WHERE T0.Id=@0 ";
                    DbProvider.dbApp.Execute(ssql, model.Id, model.Id);

                    SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tm_ApprovalTemplate), "add", keyValue);

                    scope.Complete();
                }
            }
        }

        public void Update(ApprovalTemplateModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId, "before", typeof(Tm_ApprovalTemplate), "update", keyValue);

                    Tm_ApprovalTemplate tm_ApprovalTemplate = DbProvider.dbApp.SingleOrDefault<Tm_ApprovalTemplate>((Object)model.Id);

                    if (tm_ApprovalTemplate != null)
                    {

                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_ApprovalTemplate, false, exceptColumns);



                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_ApprovalTemplate.ModifiedDate = dtModified;
                        tm_ApprovalTemplate.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_ApprovalTemplate, tm_ApprovalTemplate.getModifiedColumns().Keys);

                        Detail_User(model, model.Id);
                        Detail_Role(model, model.Id);

                        if (model.DetailStages_ != null)
                        {
                            if (model.DetailStages_.insertedRowValues != null)
                            {
                                foreach (var cc in model.DetailStages_.insertedRowValues)
                                {
                                    Detail_Add(cc, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailStages_.modifiedRowValues != null)
                            {
                                foreach (var cc in model.DetailStages_.modifiedRowValues)
                                {
                                    Detail_Update(cc, model._UserId);
                                }
                            }

                            if (model.DetailStages_.deletedRowKeys != null)
                            {
                                foreach (var detId in model.DetailStages_.deletedRowKeys)
                                {
                                    ApprovalTemplate_StageModel stageModel = new ApprovalTemplate_StageModel();
                                    stageModel.DetId = detId;
                                    Detail_Delete(stageModel);
                                }
                            }
                        }

                        string ssql = @"UPDATE T0 
                                    SET T0.Step= T1.Step
                                    FROM Tm_ApprovalTemplate_Stage T0 
                                    INNER JOIN (
	                                    SELECT  ROW_NUMBER() OVER ( ORDER BY T1.SortCode, T1.DetId) AS Step, T1.DetId
	                                    FROM Tm_ApprovalTemplate T0
	                                    INNER JOIN Tm_ApprovalTemplate_Stage T1 ON T0.Id=T1.Id
	                                    WHERE T0.Id=@1
                                    ) T1 ON T0.DetId=T1.DetId
                                    WHERE T0.Id=@0 ";
                        DbProvider.dbApp.Execute(ssql, model.Id, model.Id);

                        SpNotif.SpSysTransNotif(model._UserId, "after", typeof(Tm_ApprovalTemplate), "update", keyValue);

                    }



                    scope.Complete();

                }
            }
        }

        public void Delete(ApprovalTemplateModel model)
        {
            if (model != null)
            {
                if (model.Id != 0)
                {
                    DeleteById(model._UserId, model.Id);
                }
            }
        }

        public void DeleteById(int UserId, int id = 0)
        {
            if (id != 0)
            {

                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    string keyValue = id.ToString();
                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_ApprovalTemplate), "delete", keyValue);

                    DbProvider.dbApp.Delete<Tm_ApprovalTemplate>((Object)id);

                    DbProvider.dbApp.Execute("DELETE FROM Tm_ApprovalTemplate_User  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_ApprovalTemplate_Role  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_ApprovalTemplate_Stage  WHERE Id=@Id ", new { Id = id });


                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_ApprovalTemplate), "delete", keyValue);

                    scope.Complete();
                }

            }
        }


        public ApprovalTemplateModel GetNewModel()
        {
            ApprovalTemplateModel model = new ApprovalTemplateModel();

            model.ListUsers_ = this.GetApprovalTemplate_Users(0);
            model.ListRoles_ = this.GetApprovalTemplate_Roles(0);
            model.ListStages_ = this.GetApprovalTemplate_Stages(0);

            return model;
        }

        public void Detail_User(ApprovalTemplateModel pModel, int pId)
        {

            //------------------------------
            //Detail
            //------------------------------ 
            var ssql = PetaPoco.Sql.Builder
                          .Append("SELECT * FROM  Tm_User T0 ");

            var Ticks_ = pModel.UserTicks_;
            if (Ticks_ == null)
            {
                Ticks_ = new string[] { };

            }

            List<Tm_User> items = DbProvider.dbApp.Fetch<Tm_User>(ssql);

            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

            for (int i = 0; i < items.Count; i++)
            {
                var ssql2 = PetaPoco.Sql.Builder
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_ApprovalTemplate_User T0 WHERE T0.Id = @Id AND T0.UserId=@UserId ",
                            new
                            {
                                Id = pId,
                                UserId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_ApprovalTemplate_User();
                    item.Id = pId;
                    item.UserId = items[i].Id;
                    if (Ticks_.Contains(items[i].Id.ToString()))
                    {
                        item.IsTick = "Y";
                    }
                    else
                    {
                        item.IsTick = "N";
                    }

                    item.CreatedUser = pModel._UserId;
                    item.CreatedDate = dtModified;
                    item.ModifiedUser = pModel._UserId;
                    item.ModifiedDate = dtModified;

                    DetId = (int?)DbProvider.dbApp.Insert(item);

                    //String keyValue2;
                    //keyValue2 = DetId.ToString();
                    //IMapper defaultMapper2 = null;
                    //defaultMapper2 = new ConventionMapper();
                    //var pd2 = PocoData.ForType(item.GetType(), defaultMapper2);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "add", pd2.TableInfo.PrimaryKey, keyValue2);


                }
                else
                {
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_ApprovalTemplate_User>((Object)DetId);
                    if (Ticks_.Contains(items[i].Id.ToString()))
                    {
                        item.IsTick = "Y";
                    }
                    else
                    {
                        item.IsTick = "N";
                    }

                    item.ModifiedUser = pModel._UserId;
                    item.ModifiedDate = dtModified;

                    DbProvider.dbApp.Update(item, item.getModifiedColumns().Keys);

                    //String keyValue2;
                    //keyValue2 = DetId.ToString();
                    //IMapper defaultMapper2 = null;
                    //defaultMapper2 = new ConventionMapper();
                    //var pd2 = PocoData.ForType(item.GetType(), defaultMapper2);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "update", pd2.TableInfo.PrimaryKey, keyValue2);
                }
            }


        }

        public void Detail_Role(ApprovalTemplateModel pModel, int pId)
        {

            //------------------------------
            //Detail
            //------------------------------ 
            var ssql = PetaPoco.Sql.Builder
                          .Append("SELECT * FROM  Tm_Role T0 ");

            var Ticks_ = pModel.RoleTicks_;
            if (Ticks_ == null)
            {
                Ticks_ = new string[] { };

            }

            List<Tm_Role> items = DbProvider.dbApp.Fetch<Tm_Role>(ssql);

            DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

            for (int i = 0; i < items.Count; i++)
            {
                var ssql2 = PetaPoco.Sql.Builder
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_ApprovalTemplate_Role T0 WHERE T0.Id = @Id AND T0.RoleId=@RoleId ",
                            new
                            {
                                Id = pId,
                                RoleId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_ApprovalTemplate_Role();
                    item.Id = pId;
                    item.RoleId = items[i].Id;
                    if (Ticks_.Contains(items[i].Id.ToString()))
                    {
                        item.IsTick = "Y";
                    }
                    else
                    {
                        item.IsTick = "N";
                    }

                    item.CreatedUser = pModel._UserId;
                    item.CreatedDate = dtModified;
                    item.ModifiedUser = pModel._UserId;
                    item.ModifiedDate = dtModified;

                    DetId = (int?)DbProvider.dbApp.Insert(item);

                    //String keyValue2;
                    //keyValue2 = DetId.ToString();
                    //IMapper defaultMapper2 = null;
                    //defaultMapper2 = new ConventionMapper();
                    //var pd2 = PocoData.ForType(item.GetType(), defaultMapper2);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "add", pd2.TableInfo.PrimaryKey, keyValue2);


                }
                else
                {
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_ApprovalTemplate_Role>((Object)DetId);
                    if (Ticks_.Contains(items[i].Id.ToString()))
                    {
                        item.IsTick = "Y";
                    }
                    else
                    {
                        item.IsTick = "N";
                    }

                    item.ModifiedUser = pModel._UserId;
                    item.ModifiedDate = dtModified;

                    DbProvider.dbApp.Update(item, item.getModifiedColumns().Keys);

                    //String keyValue2;
                    //keyValue2 = DetId.ToString();
                    //IMapper defaultMapper2 = null;
                    //defaultMapper2 = new ConventionMapper();
                    //var pd2 = PocoData.ForType(item.GetType(), defaultMapper2);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "update", pd2.TableInfo.PrimaryKey, keyValue2);
                }
            }


        }

        public int Detail_Add(ApprovalTemplate_StageModel model, int Id, int UserId)
        {
            int DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_ApprovalTemplate_Stage tm_ApprovalTemplate_Stage = new Tm_ApprovalTemplate_Stage();

                    CopyProperty.CopyProperties(model, tm_ApprovalTemplate_Stage, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_ApprovalTemplate_Stage.Id = Id;
                    tm_ApprovalTemplate_Stage.CreatedDate = dtModified;
                    tm_ApprovalTemplate_Stage.CreatedUser = UserId;
                    tm_ApprovalTemplate_Stage.ModifiedDate = dtModified;
                    tm_ApprovalTemplate_Stage.ModifiedUser = UserId;

                    //String keyValue;
                    DetId = (int)DbProvider.dbApp.Insert(tm_ApprovalTemplate_Stage);


                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(ApprovalTemplate_StageModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_ApprovalTemplate_Stage tm_ApprovalTemplate_Stage = DbProvider.dbApp.SingleOrDefault<Tm_ApprovalTemplate_Stage>((Object)model.DetId);

                    if (tm_ApprovalTemplate_Stage != null)
                    {

                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tm_ApprovalTemplate_Stage, false, exceptColumns);



                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_ApprovalTemplate_Stage.ModifiedDate = dtModified;
                        tm_ApprovalTemplate_Stage.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tm_ApprovalTemplate_Stage, tm_ApprovalTemplate_Stage.getModifiedColumns().Keys);


                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(ApprovalTemplate_StageModel model)
        {

            if (model != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_ApprovalTemplate_Stage>((Object)model.DetId);

                        scope.Complete();
                    }

                }
            }
        }


        public ApprovalTemplateModel GetById(int id = 0)
        {
            ApprovalTemplateModel model = null;
            if (id != 0)
            {

                Tm_ApprovalTemplate tm_ApprovalTemplate;
                tm_ApprovalTemplate = DbProvider.dbApp.SingleOrDefault<Tm_ApprovalTemplate>((Object)id);

                if (tm_ApprovalTemplate != null)
                {
                    model = new ApprovalTemplateModel();
                    CopyProperty.CopyProperties(tm_ApprovalTemplate, model, false);

                    model.ListUsers_ = this.GetApprovalTemplate_Users(id);
                    model.ListRoles_ = this.GetApprovalTemplate_Roles(id);
                    model.ListStages_ = this.GetApprovalTemplate_Stages(id);

                }
            }

            return model;
        }

        public ApprovalTemplateModel NavFirst()
        {
            ApprovalTemplateModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_ApprovalTemplate T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public ApprovalTemplateModel NavPrevious(int id = 0)
        {
            ApprovalTemplateModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_ApprovalTemplate T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public ApprovalTemplateModel NavNext(int id = 0)
        {
            ApprovalTemplateModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_ApprovalTemplate T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public ApprovalTemplateModel NavLast()
        {
            ApprovalTemplateModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_ApprovalTemplate T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }



    }

    #endregion

}