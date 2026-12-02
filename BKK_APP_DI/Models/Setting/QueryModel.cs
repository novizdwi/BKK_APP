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

namespace Models.Setting.Query
{

    #region Models



    public class QueryModel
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
        public int? GroupId { get; set; }

        [Required(ErrorMessage = "required")]
        public string QueryName { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsActive { get; set; }

        [Required(ErrorMessage = "required")]
        public string Sql { get; set; }

        public List<Query_ParamModel> ListParams_ = new List<Query_ParamModel>();

        public Query_DetailParamsModel DetailParams_ { get; set; }

        public List<Query_UserModel> ListUsers_ = new List<Query_UserModel>();

        public List<Query_RoleModel> ListRoles_ = new List<Query_RoleModel>();

        public string[] UserTicks_ { get; set; }

        public string[] RoleTicks_ { get; set; }

    }



    public class Query_ParamModel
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



    public class Query_DetailParamsModel
    {
        public List<int> deletedRowKeys { get; set; }
        public List<Query_ParamModel> insertedRowValues { get; set; }
        public List<Query_ParamModel> modifiedRowValues { get; set; }
    }

    public class Query_UserModel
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

    public class Query_RoleModel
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

    public class QueryService
    {

        public List<Query_ParamModel> GetQuery_Params(int id = 0)
        {
            string ssql = "SELECT * FROM Tm_Query_Param T0 WHERE T0.Id=@Id ORDER BY T0.SortCode, T0.DetId  ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Query_ParamModel>(sql);
        }

        public List<Query_UserModel> GetQuery_Users(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS UserId, T0.UserName AS UserName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_User T0 "
                            + " LEFT JOIN Tm_Query_User T1 ON T0.Id=T1.UserId  AND T1.Id=@Id "
                            + " ORDER BY T0.[UserName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Query_UserModel>(sql);
        }

        public List<Query_RoleModel> GetQuery_Roles(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS RoleId,T0.RoleName AS RoleName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_Role T0 "
                            + " LEFT JOIN Tm_Query_Role T1 ON T0.Id=T1.RoleId  AND T1.Id=@Id "
                            + " ORDER BY T0.[RoleName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Query_RoleModel>(sql);
        }


        public void Add(QueryModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    int Id = 0;

                    Tm_Query tm_Query = new Tm_Query();

                    CopyProperty.CopyProperties(model, tm_Query, false);

                    tm_Query.TransType = "Query";


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_Query.CreatedDate = dtModified;
                    tm_Query.CreatedUser = model._UserId;
                    tm_Query.ModifiedDate = dtModified;
                    tm_Query.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_Query);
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

                    SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Query), "add", keyValue); 

                    scope.Complete();
                }
            }
        }

        public void Update(QueryModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Query), "update", keyValue); 

                    Tm_Query tm_Query = DbProvider.dbApp.SingleOrDefault<Tm_Query>((Object)model.Id);

                    if (tm_Query != null)
                    {

                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Query, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Query.ModifiedDate = dtModified;
                        tm_Query.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_Query, tm_Query.getModifiedColumns().Keys);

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
                                    Query_ParamModel model2 = new Query_ParamModel();
                                    model2.DetId = param;
                                    Detail_Delete(model2);
                                }
                            }
                        }

                        Detail_User(model, model.Id);
                        Detail_Role(model, model.Id);

                        SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Query), "update", keyValue); 
                    }



                    scope.Complete();

                }
            }
        }

        public void Delete(QueryModel model)
        {
            if (model != null)
            {
                if (model.Id != 0)
                {
                    DeleteById( model._UserId,model.Id);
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

                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Query), "delete", keyValue); 

                    DbProvider.dbApp.Execute("DELETE FROM Tm_Query_User  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Query_Role  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Query_Param  WHERE Id=@Id ", new { Id = id });

                    DbProvider.dbApp.Delete<Tm_Query>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Query), "delete", keyValue); 

                    scope.Complete();
                }

            }
        }

        public void Detail_User(QueryModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Query_User T0 WHERE T0.Id = @Id AND T0.UserId=@UserId ",
                            new
                            {
                                Id = pId,
                                UserId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Query_User();
                    item.Id = pId;
                    item.UserId = items[i].Id ;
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Query_User>((Object)DetId);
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

        public void Detail_Role(QueryModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Query_Role T0 WHERE T0.Id = @Id AND T0.RoleId=@RoleId ",
                            new
                            {
                                Id = pId,
                                RoleId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Query_Role();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Query_Role>((Object)DetId);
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


        public QueryModel GetNewModel()
        {
            QueryModel model = new QueryModel();
            model.ListUsers_ = this.GetQuery_Users(0);
            model.ListRoles_ = this.GetQuery_Roles(0);

            return model;
        }

        public QueryModel GetById(int id = 0)
        {
            QueryModel model = null;
            if (id != 0)
            {

                Tm_Query tm_Query;
                tm_Query = DbProvider.dbApp.SingleOrDefault<Tm_Query>((Object)id);

                if (tm_Query != null)
                {
                    model = new QueryModel();
                    CopyProperty.CopyProperties(tm_Query, model, false);

                    model.ListParams_ = this.GetQuery_Params(id);

                    model.ListUsers_ = this.GetQuery_Users(id);
                    model.ListRoles_ = this.GetQuery_Roles(id);
                }
            }

            return model;
        }

        public QueryModel NavFirst()
        {
            QueryModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Query T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public QueryModel NavPrevious(int id = 0)
        {
            QueryModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Query T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public QueryModel NavNext(int id = 0)
        {
            QueryModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Query T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public QueryModel NavLast()
        {
            QueryModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Query T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }


        //---------------------------------------
        //Query_ParamModel
        //--------------------------------------- 
        public int Detail_Add(Query_ParamModel model, int Id, int UserId)
        {
            int DetId = 0;

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_Query_Param tm_Query_Param = new Tm_Query_Param();

                    CopyProperty.CopyProperties(model, tm_Query_Param, false);

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                    tm_Query_Param.Id = Id;
                    tm_Query_Param.CreatedDate = dtModified;
                    tm_Query_Param.CreatedUser = UserId;
                    tm_Query_Param.ModifiedDate = dtModified;
                    tm_Query_Param.ModifiedUser = UserId;

                    //String keyValue;
                    DetId = (int)DbProvider.dbApp.Insert(tm_Query_Param);
                    //keyValue = DetId.ToString();
                    //IMapper defaultMapper = null;
                    //defaultMapper = new ConventionMapper();
                    //var pd = PocoData.ForType(tm_Query_Param.GetType(), defaultMapper);
                    //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "add", pd.TableInfo.PrimaryKey, keyValue);


                    scope.Complete();
                }
            }

            return DetId;

        }

        public void Detail_Update(Query_ParamModel model, int UserId)
        {

            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    Tm_Query_Param tm_Query_Param = DbProvider.dbApp.SingleOrDefault<Tm_Query_Param>((Object)model.DetId);

                    if (tm_Query_Param != null)
                    {

                        var exceptColumns = new string[] { "DetId", "Id" };
                        CopyProperty.CopyProperties(model, tm_Query_Param, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Query_Param.ModifiedDate = dtModified;
                        tm_Query_Param.ModifiedUser = UserId;

                        DbProvider.dbApp.Update(tm_Query_Param, tm_Query_Param.getModifiedColumns().Keys);

                        //String keyValue;
                        //keyValue = model.Id.ToString();
                        //IMapper defaultMapper = null;
                        //defaultMapper = new ConventionMapper();
                        //var pd = PocoData.ForType(tm_Query_Param.GetType(), defaultMapper);
                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "update", pd.TableInfo.PrimaryKey, keyValue);
                    }

                    scope.Complete();

                }
            }
        }

        public void Detail_Delete(Query_ParamModel model)
        {

            if (model.DetId != null)
            {
                if (model.DetId != 0)
                {
                    using (var scope = DbProvider.dbApp.GetTransaction())
                    {
                        DbProvider.dbApp.Delete<Tm_Query_Param>((Object)model.DetId);

                        //String keyValue = model.DetId.ToString();
                        //IMapper defaultMapper = null;
                        //defaultMapper = new ConventionMapper();
                        //var pd = PocoData.ForType(typeof(Tm_Query_Param), defaultMapper);
                        //SpNotif.SpSysTransNotif(model._UserId,"after", typeof(kamuhhhh), "delete", pd.TableInfo.PrimaryKey, keyValue);

                        scope.Complete();
                    }

                }
            }
        }


    }

    #endregion

}