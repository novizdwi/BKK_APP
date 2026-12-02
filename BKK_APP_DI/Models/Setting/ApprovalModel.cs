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

namespace Models.Setting.Approval
{

    #region Models



    public class ApprovalModel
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
        public string FormCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string ApprovalName { get; set; }

        [Required(ErrorMessage = "required")]
        public string IsActive { get; set; } 

        public List<Approval_UserModel> ListUsers_ = new List<Approval_UserModel>();

        public List<Approval_RoleModel> ListRoles_ = new List<Approval_RoleModel>();

        public string[] UserTicks_ { get; set; }

        public string[] RoleTicks_ { get; set; }

    }

    public class Approval_UserModel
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

    public class Approval_RoleModel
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

    public class ApprovalService
    {
        public List<Approval_UserModel> GetApproval_Users(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS UserId, T0.UserName AS UserName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_User T0 "
                            + " LEFT JOIN Tm_Approval_User T1 ON T0.Id=T1.UserId  AND T1.Id=@Id "
                            + " ORDER BY T0.[UserName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Approval_UserModel>(sql);
        }

        public List<Approval_RoleModel> GetApproval_Roles(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, ISNULL(T1.DetId,0) AS DetId, T0.Id AS RoleId,T0.RoleName AS RoleName_, ISNULL(T1.IsTick,'') AS IsTick   "
                            + " FROM Tm_Role T0 "
                            + " LEFT JOIN Tm_Approval_Role T1 ON T0.Id=T1.RoleId  AND T1.Id=@Id "
                            + " ORDER BY T0.[RoleName]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Approval_RoleModel>(sql);
        }


        public void Add(ApprovalModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    int Id = 0;

                    Tm_Approval tm_Approval = new Tm_Approval();

                    CopyProperty.CopyProperties(model, tm_Approval, false);

                    tm_Approval.TransType = "Approval";


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_Approval.CreatedDate = dtModified;
                    tm_Approval.CreatedUser = model._UserId;
                    tm_Approval.ModifiedDate = dtModified;
                    tm_Approval.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_Approval);
                    keyValue = Id.ToString();
                   
                    Detail_User(model, Id);
                    Detail_Role(model, Id);

                    SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Approval), "add", keyValue); 

                    scope.Complete();
                }
            }
        }

        public void Update(ApprovalModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Approval), "update", keyValue); 

                    Tm_Approval tm_Approval = DbProvider.dbApp.SingleOrDefault<Tm_Approval>((Object)model.Id);

                    if (tm_Approval != null)
                    {

                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Approval, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Approval.ModifiedDate = dtModified;
                        tm_Approval.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_Approval, tm_Approval.getModifiedColumns().Keys);

                       

                        Detail_User(model, model.Id);
                        Detail_Role(model, model.Id);

                        SpNotif.SpSysTransNotif(model._UserId,"after",typeof(Tm_Approval), "update", keyValue); 
                    }



                    scope.Complete();

                }
            }
        }

        public void Delete(ApprovalModel model)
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

                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Approval), "delete", keyValue); 

                    DbProvider.dbApp.Execute("DELETE FROM Tm_Approval_User  WHERE Id=@Id ", new { Id = id });
                    DbProvider.dbApp.Execute("DELETE FROM Tm_Approval_Role  WHERE Id=@Id ", new { Id = id });

                    DbProvider.dbApp.Delete<Tm_Approval>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Approval), "delete", keyValue); 

                    scope.Complete();
                }

            }
        }

        public void Detail_User(ApprovalModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Approval_User T0 WHERE T0.Id = @Id AND T0.UserId=@UserId ",
                            new
                            {
                                Id = pId,
                                UserId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Approval_User();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Approval_User>((Object)DetId);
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

        public void Detail_Role(ApprovalModel pModel, int pId)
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
                            .Append("SELECT TOP 1 T0.DetId FROM  Tm_Approval_Role T0 WHERE T0.Id = @Id AND T0.RoleId=@RoleId ",
                            new
                            {
                                Id = pId,
                                RoleId = items[i].Id
                            });

                int? DetId = DbProvider.dbApp.ExecuteScalar<int?>(ssql2);

                if (DetId == null)
                {
                    var item = new Tm_Approval_Role();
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
                    var item = DbProvider.dbApp.SingleOrDefault<Tm_Approval_Role>((Object)DetId);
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


        public ApprovalModel GetNewModel()
        {
            ApprovalModel model = new ApprovalModel();
            model.ListUsers_ = this.GetApproval_Users(0);
            model.ListRoles_ = this.GetApproval_Roles(0);

            return model;
        }

        public ApprovalModel GetById(int id = 0)
        {
            ApprovalModel model = null;
            if (id != 0)
            {

                Tm_Approval tm_Approval;
                tm_Approval = DbProvider.dbApp.SingleOrDefault<Tm_Approval>((Object)id);

                if (tm_Approval != null)
                {
                    model = new ApprovalModel();
                    CopyProperty.CopyProperties(tm_Approval, model, false);

                    model.ListUsers_ = this.GetApproval_Users(id);
                    model.ListRoles_ = this.GetApproval_Roles(id);
                }
            }

            return model;
        }

        public ApprovalModel NavFirst()
        {
            ApprovalModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Approval T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public ApprovalModel NavPrevious(int id = 0)
        {
            ApprovalModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Approval T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public ApprovalModel NavNext(int id = 0)
        {
            ApprovalModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Approval T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public ApprovalModel NavLast()
        {
            ApprovalModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Approval T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }


    }

    #endregion

}