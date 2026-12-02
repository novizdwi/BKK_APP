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

namespace Models.Setting.Layout
{

    #region Models

    public static class LayoutGetList
    {
       
    }

    public class LayoutModel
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
        public string LayoutFormCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string LayoutName { get; set; }

        public string Description { get; set; }

        public Guid? Uid { get; set; }

        public byte[] Data { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsActive { get; set; }

        [Required(ErrorMessage = "required")]
        public string OutputType { get; set; }

        public List<Layout_UserModel> ListUsers_ = new List<Layout_UserModel>();

        public List<Layout_RoleModel> ListRoles_ = new List<Layout_RoleModel>();

        public string[] UserTicks_ { get; set; }

        public string[] RoleTicks_ { get; set; }

    }

    public class Layout_UserModel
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

    public class Layout_RoleModel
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

    public class LayoutService : IMasterService<LayoutModel, int>
    {

        public List<Layout_UserModel> GetLayout_Users(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS UserId, T0.UserName AS UserName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_User T0 "
                            + " LEFT JOIN Tm_Layout_User T1 ON T0.Id=T1.UserId  AND T1.Id=@Id "
                            + " ORDER BY T0.[UserName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Layout_UserModel>(sql);
        }

        public List<Layout_RoleModel> GetLayout_Roles(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS RoleId,T0.RoleName AS RoleName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_Role T0 "
                            + " LEFT JOIN Tm_Layout_Role T1 ON T0.Id=T1.RoleId  AND T1.Id=@Id "
                            + " ORDER BY T0.[RoleName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Layout_RoleModel>(sql);
        }


        public void Add(LayoutModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    //var uid = Guid.NewGuid();
                    Tm_Layout tm_Layout = new Tm_Layout();

                    CopyProperty.CopyProperties(model, tm_Layout, false);

                    tm_Layout.TransType = "Layout";


                    if (model._HiddenUid != "")
                    {
                        tm_Layout.Uid = Guid.Parse(model._HiddenUid);
                    }

                    if ((model._HiddenUid != "") && (model.Data != null))
                    {
                        tm_Layout.Data = model.Data;
                    }

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_Layout.CreatedDate = dtModified;
                    tm_Layout.CreatedUser = model._UserId;
                    tm_Layout.ModifiedDate = dtModified;
                    tm_Layout.ModifiedUser = model._UserId;


                    int keyValue;
                    keyValue = (int)DbProvider.dbApp.Insert(tm_Layout); 

                    Detail_User(model, keyValue);
                    Detail_Role(model, keyValue);

                    SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Layout), "add", keyValue.ToString());


                    scope.Complete();
                }
            }
        }

        public void Update(LayoutModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();
                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Layout), "update", keyValue);


                    Tm_Layout tm_Layout = DbProvider.dbApp.SingleOrDefault<Tm_Layout>((Object)model.Id);

                    if (tm_Layout != null)
                    {
                        var uid = Guid.NewGuid();

                        var exceptColumns = new string[] { "Id", "Uid", "Data", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Layout, false, exceptColumns);


                        if (model._HiddenUid != "")
                        {
                            tm_Layout.Uid = Guid.Parse(model._HiddenUid);
                        }

                        if ((model._HiddenUid != "") && (model.Data != null))
                        {
                            tm_Layout.Data = model.Data;
                        }

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Layout.ModifiedDate = dtModified;
                        tm_Layout.ModifiedUser = model._UserId;


                        DbProvider.dbApp.Update(tm_Layout, tm_Layout.getModifiedColumns().Keys);

                      
                       
                        Detail_User(model, model.Id);
                        Detail_Role(model, model.Id); 

                        SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Layout), "update", keyValue);

                    }

                    scope.Complete();

                }

            }
        }

        public void Delete(LayoutModel model)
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
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue = id.ToString();

                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Layout), "delete", keyValue);


                    DbProvider.dbApp.Execute("DELETE FROM Tm_Layout_User  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Layout_Role  WHERE Id=@Id ", new { Id = id });

                    DbProvider.dbApp.Delete<Tm_Layout>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Layout), "delete", keyValue);

                    scope.Complete();
                }

            }
        }


        public void Detail_User(LayoutModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Layout_User T0 WHERE T0.Id = @Id AND T0.UserId=@UserId ",
                            new
                            {
                                Id = pId,
                                UserId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Layout_User();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Layout_User>((Object)DetId);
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

        public void Detail_Role(LayoutModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Layout_Role T0 WHERE T0.Id = @Id AND T0.RoleId=@RoleId ",
                            new
                            {
                                Id = pId,
                                RoleId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Layout_Role();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Layout_Role>((Object)DetId);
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


        public LayoutModel GetNewModel()
        {
            LayoutModel model = new LayoutModel(); 

            model.ListUsers_ = this.GetLayout_Users(0);
            model.ListRoles_ = this.GetLayout_Roles(0);
            return model;
        }

        public LayoutModel GetById(int id = 0)
        {
            LayoutModel model = null;
            if (id != 0)
            {

                Tm_Layout tm_Layout;
                tm_Layout = DbProvider.dbApp.SingleOrDefault<Tm_Layout>((Object)id);

                if (tm_Layout != null)
                {
                    model = new LayoutModel();
                    CopyProperty.CopyProperties(tm_Layout, model, false);

                    model.ListUsers_ = this.GetLayout_Users(id);
                    model.ListRoles_ = this.GetLayout_Roles(id);
                }
            }

            return model;
        }

        public LayoutModel NavFirst()
        {
            LayoutModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Layout T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public LayoutModel NavPrevious(int id = 0)
        {
            LayoutModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Layout T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public LayoutModel NavNext(int id = 0)
        {
            LayoutModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Layout T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public LayoutModel NavLast()
        {
            LayoutModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Layout T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

    }

    #endregion

}