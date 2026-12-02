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

namespace Models.Authentication.Role
{

    #region Models



    public class RoleModel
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
        public string RoleName { get; set; }

        public string ChkValues { get; set; }

        public string ChkNames { get; set; }

        public List<Role_AuthModel> role_Auths { get; set; }

         


    }

    public class Role_AuthModel
    {
        public int Id { get; set; }
        public string MenuCode { get; set; }
        public string IsAccess { get; set; }
        public string MenuName { get; set; }
        public string ParentCode { get; set; }
        public string Url { get; set; }
    }
     

    #endregion

    #region Services

    public class RoleService : IMasterService<RoleModel, int>
    {
        public List<Role_AuthModel> GetRole_Auths(int id = 0)
        {
            string ssql = "SELECT @Id AS Id, T0.MenuCode AS MenuCode, ISNULL(T1.IsAccess,'') AS IsAccess, T0.MenuName,T0.ParentCode,T0.Url "
                            + " FROM Ts_Menu T0 "
                            + " LEFT JOIN Tm_Role_Auth T1 ON T0.MenuCode=T1.MenuCode  AND T1.Id=@Id "
                            + " ORDER BY T0.[Sort]";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    Id = id
                }
            );

            return DbProvider.dbApp.Fetch<Role_AuthModel>(sql);
        }

        

        public void Add(RoleModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    if (this.GetById(model.Id) != null)
                    {
                        throw new Exception("[VALIDATION]-Role Id sudah ada");
                    }
                    else
                    {

                        Tm_Role tm_Role = new Tm_Role();

                        CopyProperty.CopyProperties(model, tm_Role, false);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Role.TransType = "Role";

                        tm_Role.CreatedDate = dtModified;
                        tm_Role.CreatedUser = model._UserId;
                        tm_Role.ModifiedDate = dtModified;
                        tm_Role.ModifiedUser = model._UserId;

                        var Id = (int)DbProvider.dbApp.Insert(tm_Role);

                        string keyValue;
                        keyValue = Id.ToString();

                        if (model.role_Auths != null)
                        {
                            if (model.role_Auths.Count > 0)
                            {
                                for (int i = 0; i < model.role_Auths.Count; i++)
                                {
                                    Tm_Role_Auth tm_Role_Auth = new Tm_Role_Auth();
                                    tm_Role_Auth.Id = Id;
                                    tm_Role_Auth.MenuCode = model.role_Auths[i].MenuCode;
                                    tm_Role_Auth.IsAccess = model.role_Auths[i].IsAccess;
                                    DbProvider.dbApp.Insert(tm_Role_Auth);
                                }

                            }
                        } 

                       

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Role), "add", keyValue);
                    }

                    scope.Complete();
                }
            }
        }

        public void Update(RoleModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    string keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Role), "update", keyValue.ToString());


                    Tm_Role tm_Role = DbProvider.dbApp.SingleOrDefault<Tm_Role>((Object)model.Id);

                    if (tm_Role != null)
                    {

                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Role, false, exceptColumns);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Role.ModifiedDate = dtModified;
                        tm_Role.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_Role, tm_Role.getModifiedColumns().Keys);

                        if (model.role_Auths != null)
                        {
                            if (model.role_Auths.Count > 0)
                            {
                                for (int i = 0; i < model.role_Auths.Count; i++)
                                {
                                    Tm_Role_Auth tm_Role_Auth = new Tm_Role_Auth();
                                    tm_Role_Auth.Id = model.Id;
                                    tm_Role_Auth.MenuCode = model.role_Auths[i].MenuCode;
                                    tm_Role_Auth.IsAccess = model.role_Auths[i].IsAccess;

                                    Tm_Role_Auth item = DbProvider.dbApp.SingleOrDefault<Tm_Role_Auth>("SELECT * FROM Tm_Role_Auth T0 WHERE T0.Id=@0 AND T0.MenuCode=@1", model.Id, model.role_Auths[i].MenuCode);

                                    if (item == null)
                                    {
                                        DbProvider.dbApp.Insert(tm_Role_Auth);
                                    }
                                    else
                                    {
                                        tm_Role_Auth.DetId = item.DetId;
                                        DbProvider.dbApp.Update(tm_Role_Auth);
                                    }

                                }

                            }
                        }
                        

 

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Role), "update", keyValue.ToString());

                        scope.Complete();

                    }

                }

            }
        }

        public void Delete(RoleModel model)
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
                    string keyValue = id.ToString();

                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Role), "delete", keyValue);

                    DbProvider.dbApp.Delete<Tm_Role>((Object)id);

                    DbProvider.dbApp.Execute("DELETE FROM Tm_Role_Auth  WHERE Id=@0 ", id);

                   

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Role), "delete", keyValue);

                    scope.Complete();
                }

            }
        }


        public RoleModel GetNewModel()
        {
            RoleModel model = new RoleModel();
            model.role_Auths = this.GetRole_Auths(0);
 

            return model;
        }

        public RoleModel GetById(int id = 0)
        {
            RoleModel model = null;
            if (id != 0)
            {

                Tm_Role tm_Role;
                tm_Role = DbProvider.dbApp.SingleOrDefault<Tm_Role>((Object)id);

                if (tm_Role != null)
                {
                    model = new RoleModel();
                    CopyProperty.CopyProperties(tm_Role, model, false);

                    model.role_Auths = this.GetRole_Auths(id);
 
                }
            }

            return model;
        }

        public RoleModel NavFirst()
        {
            RoleModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Role T0 ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public RoleModel NavPrevious(int id = 0)
        {
            RoleModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Role T0 WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public RoleModel NavNext(int id = 0)
        {
            RoleModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Role T0 WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public RoleModel NavLast()
        {
            RoleModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Role T0 ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }


    }

    #endregion

}