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

namespace Models.Setting.Report
{

    #region Models


    public static class ReportGetList
    {



    }



    public class ReportModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public string _HiddenUid { get; set; }

        public int Id { get; set; }

        [Required(ErrorMessage = "required")]
        public int? GroupId { get; set; }

        [Required(ErrorMessage = "required")]
        public string ReportName { get; set; }

        public string Description { get; set; }

        public Guid? Uid { get; set; }

        public byte[] Data { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsActive { get; set; }

        [Required(ErrorMessage = "required")]
        public string OutputType { get; set; }

        public List<Report_ParamModel> ListParams_ = new List<Report_ParamModel>();

        public Report_DetailParamsModel DetailParams_ { get; set; }

        public List<Report_UserModel> ListUsers_ = new List<Report_UserModel>();

        public List<Report_RoleModel> ListRoles_ = new List<Report_RoleModel>();

        public string[] UserTicks_ { get; set; }

        public string[] RoleTicks_ { get; set; }





    }

    public class Report_ParamModel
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

        public string SortCode { get; set; }

        public string ParamName { get; set; }

        public string IsMandatory { get; set; }

        public string IsHide { get; set; } 

        public string TypeData { get; set; }

        public string Caption { get; set; }

        public string DefaultValue { get; set; }

        public string Sql { get; set; }

        public string TypeControl { get; set; }

        public string TypeChoose { get; set; }
    }



    public class Report_DetailParamsModel
    {
        public List<int> deletedRowKeys { get; set; }
        public List<Report_ParamModel> insertedRowValues { get; set; }
        public List<Report_ParamModel> modifiedRowValues { get; set; }
    }

    public class Report_UserModel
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

    public class Report_RoleModel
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


    #endregion

    #region Services

    public class ReportService
    {
        public List<Report_ParamModel> GetReport_Params(int id = 0)
        {
            string ssql = "SELECT * FROM Tm_Report_Param T0 WHERE T0.Id=@Id ORDER BY T0.SortCode, T0.DetId  ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Report_ParamModel>(sql);
        }

        public List<Report_UserModel> GetReport_Users(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS UserId,T0.UserName AS UserName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_User T0 "
                            + " LEFT JOIN Tm_Report_User T1 ON T0.Id=T1.UserId  AND T1.Id=@Id "
                            + " ORDER BY T0.[UserName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Report_UserModel>(sql);
        }

        public List<Report_RoleModel> GetReport_Roles(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS RoleId,T0.RoleName AS RoleName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_Role T0 "
                            + " LEFT JOIN Tm_Report_Role T1 ON T0.Id=T1.RoleId  AND T1.Id=@Id "
                            + " ORDER BY T0.[RoleName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Report_RoleModel>(sql);
        }


        public void Add(ReportModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    int Id = 0;

                    Tm_Report tm_Report = new Tm_Report();

                    CopyProperty.CopyProperties(model, tm_Report, false); 

                    tm_Report.TransType = "Report";

                    if (model._HiddenUid != "")
                    {
                        tm_Report.Uid = Guid.Parse(model._HiddenUid);
                    }

                    if ((model._HiddenUid != "") && (model.Data != null))
                    {
                        tm_Report.Data = model.Data;
                    }

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_Report.CreatedDate = dtModified;
                    tm_Report.CreatedUser = model._UserId;
                    tm_Report.ModifiedDate = dtModified;
                    tm_Report.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_Report);
                    keyValue = Id.ToString();

                    if (model.DetailParams_ != null)
                    {
                        foreach (var pax in model.DetailParams_.insertedRowValues)
                        {
                            Detail_Add(pax, Id, model._UserId);
                        }
                    }
                    Detail_User(model, Id);
                    Detail_Role(model, Id);


                    SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Report), "add", keyValue);

                    scope.Complete();
                }
            }
        }

        public void Update(ReportModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Report), "update", keyValue);

                    Tm_Report tm_Report = DbProvider.dbApp.SingleOrDefault<Tm_Report>((Object)model.Id);

                    if (tm_Report != null)
                    {

                        var exceptColumns = new string[] { "Id", "Uid", "Data", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Report, false, exceptColumns);

                        if (model._HiddenUid != "")
                        {
                            tm_Report.Uid = Guid.Parse(model._HiddenUid);
                        }

                        if ((model._HiddenUid != "") && (model.Data != null))
                        {
                            tm_Report.Data = model.Data;
                        }

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Report.ModifiedDate = dtModified;
                        tm_Report.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_Report, tm_Report.getModifiedColumns().Keys);



                        if (model.DetailParams_ != null)
                        {
                            if (model.DetailParams_.insertedRowValues != null)
                            {
                                foreach (var param in model.DetailParams_.insertedRowValues)
                                {
                                    Detail_Add(param, model.Id, model._UserId);
                                }
                            }

                            if (model.DetailParams_.modifiedRowValues != null)
                            {
                                foreach (var param in model.DetailParams_.modifiedRowValues)
                                {
                                    Detail_Update(param, model._UserId);
                                }
                            }

                            if (model.DetailParams_.deletedRowKeys != null)
                            {
                                foreach (var param in model.DetailParams_.deletedRowKeys)
                                {
                                    Report_ParamModel model2 = new Report_ParamModel();
                                    model2.DetId = param;
                                    Detail_Delete(model2);
                                }
                            }
                        }

                        Detail_User(model, model.Id);
                        Detail_Role(model, model.Id);

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Report), "update", keyValue);

                    }



                    scope.Complete();

                }
            }
        }

        public void Delete(ReportModel model)
        {
            if (model != null)
            {
                if (model.Id != 0)
                {
                    DeleteById(model._UserId,model.Id);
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
                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Report), "delete", keyValue);


                    DbProvider.dbApp.Execute("DELETE FROM Tm_Report_User  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Report_Role  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Report_Param  WHERE Id=@Id ", new { Id = id });

                    DbProvider.dbApp.Delete<Tm_Report>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Report), "delete", keyValue);

                    scope.Complete();
                }

            }
        }

        public void Detail_User(ReportModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Report_User T0 WHERE T0.Id = @Id AND T0.UserId=@UserId ",
                            new
                            {
                                Id = pId,
                                UserId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Report_User();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Report_User>((Object)DetId);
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

        public void Detail_Role(ReportModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Report_Role T0 WHERE T0.Id = @Id AND T0.RoleId=@RoleId ",
                            new
                            {
                                Id = pId,
                                RoleId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Report_Role();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Report_Role>((Object)DetId);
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


        public ReportModel GetNewModel()
        {
            ReportModel model = new ReportModel();
            //model.ListParams_ = this.GetReport_Params(0);
            model.ListUsers_ = this.GetReport_Users(0);
            model.ListRoles_ = this.GetReport_Roles(0);

            return model;
        }

        public ReportModel GetById(int id = 0)
        {
            ReportModel model = null;
            if (id != 0)
            {

                Tm_Report tm_Report;
                tm_Report = DbProvider.dbApp.SingleOrDefault<Tm_Report>((Object)id);

                if (tm_Report != null)
                {
                    model = new ReportModel();
                    CopyProperty.CopyProperties(tm_Report, model, false);

                    model.ListParams_ = this.GetReport_Params(id);

                    model.ListUsers_ = this.GetReport_Users(id);
                    model.ListRoles_ = this.GetReport_Roles(id);
                }
            }

            return model;
        }

        public ReportModel NavFirst()
        {
            ReportModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Report T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public ReportModel NavPrevious(int id = 0)
        {
            ReportModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Report T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public ReportModel NavNext(int id = 0)
        {
            ReportModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Report T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public ReportModel NavLast()
        {
            ReportModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Report T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }



        //---------------------------------------
        //Report_ParamModel
        //--------------------------------------- 
        public int Detail_Add(Report_ParamModel model, int Id, int UserId)
        {
            int DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_Report_Param tm_Report_Param = new Tm_Report_Param();

                    CopyProperty.CopyProperties(model, tm_Report_Param, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_Report_Param.Id = Id;
                    tm_Report_Param.CreatedDate = dtModified;
                    tm_Report_Param.CreatedUser = UserId;
                    tm_Report_Param.ModifiedDate = dtModified;
                    tm_Report_Param.ModifiedUser = UserId;

                    //String keyValue;
                    DetId = (int)DbProvider.dbApp.Insert(tm_Report_Param);
                    //keyValue = DetId.ToString();
                    //IMapper defaultMapper = null;
                    //defaultMapper = new ConventionMapper();
                    //var pd = PocoData.ForType(tm_Report_Param.GetType(), defaultMapper);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "add", pd.TableInfo.PrimaryKey, keyValue);


                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(Report_ParamModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_Report_Param tm_Report_Param = DbProvider.dbApp.SingleOrDefault<Tm_Report_Param>((Object)model.DetId);

                    if (tm_Report_Param != null)
                    {

                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tm_Report_Param, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Report_Param.ModifiedDate = dtModified;
                        tm_Report_Param.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tm_Report_Param, tm_Report_Param.getModifiedColumns().Keys);

                        //String keyValue;
                        //keyValue = model.Id.ToString();
                        //IMapper defaultMapper = null;
                        //defaultMapper = new ConventionMapper();
                        //var pd = PocoData.ForType(tm_Report_Param.GetType(), defaultMapper);
                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "update", pd.TableInfo.PrimaryKey, keyValue);
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(Report_ParamModel model)
        {

            if (model.DetId != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_Report_Param>((Object)model.DetId);

                        //String keyValue = model.DetId.ToString();
                        //IMapper defaultMapper = null;
                        //defaultMapper = new ConventionMapper();
                        //var pd = PocoData.ForType(typeof(Tm_Report_Param), defaultMapper);
                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "delete", pd.TableInfo.PrimaryKey, keyValue);

                        scope.Complete();
                    }

                }
            }
        }


    }

    #endregion

}