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

namespace Models.Authentication.User
{

    #region Models

    public static class UserGetList
    {
        public static void UpdateLastController(int UserId, string ControllerName)
        {

            DbProvider.dbApp.Execute("UPDATE T0 SET T0.LastController=@1 FROM Tm_User T0 WHERE T0.Id=@0", UserId, ControllerName);


        }
    }

    public class UserModel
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
        public string UserName { get; set; }

        [Required(ErrorMessage = "required")]
        public string FirstName { get; set; }

        public string MidleName { get; set; }

        public string LastName { get; set; }

        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [EmailAddress]
        public string Email { get; set; }

        public bool? isSetEmailPassword_ { get; set; }

        public string EmailPassword_ { get; set; }

        [Display(Name = "Confirm Email Password")]
        [Compare("EmailPassword_", ErrorMessage = "The Adminpass you entered do not match")]
        public string EmailPassword_Confirm_ { get; set; }


        public bool? isSetPassword { get; set; }

        public string Password { get; set; }

        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The Adminpass you entered do not match")]
        public string Password_Confirm { get; set; }

        [Required(ErrorMessage = "required")]
        public int? RoleId { get; set; } 

        public string EmpCode { get; set; }
        public string BranchCode { get; set; }
        public string DepartmentCode { get; set; }
        public string Outlet { get; set; }

        public List<User_AuthDepartmentModel> ListAuthDepartment_ = new List<User_AuthDepartmentModel>();

        public string[] AuthDepartmentTicks_ { get; set; }

    }

    public class User_AuthDepartmentModel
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

        public string DepartmentCode { get; set; }

        public string IsTick { get; set; }

        public string DepartmentCode_ { get; set; }

        public string DepartmentName_ { get; set; }
    }


    #endregion

    #region Services

    public class UserService : IMasterService<UserModel, int>
    {

        public void Add(UserModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    if (model.Password != model.Password_Confirm)
                    {
                        throw new Exception("[VALIDATION]-The Adminpass you entered do not match");
                    }
                    else if (model.EmailPassword_ != model.EmailPassword_Confirm_)
                    {
                        throw new Exception("[VALIDATION]-The email Adminpass you entered do not match");
                    }
                    else if (this.GetById(model.Id) != null)
                    {
                        throw new Exception("[VALIDATION]-User code sudah ada");
                    }
                    else
                    {
                        Tm_User tm_User = new Tm_User();

                        CopyProperty.CopyProperties(model, tm_User, false);

                        if (model.isSetEmailPassword_ == true)
                        {
                            tm_User.EmailPassword = Encryption.Encrypt(model.EmailPassword_ == null ? "" : model.EmailPassword_);
                        }
                        else
                        {
                            tm_User.EmailPassword = Encryption.Encrypt("");
                        }


                        if (model.isSetPassword == true)
                        {
                            tm_User.Pwd = Encryption.Encrypt(model.Password == null ? "" : model.Password);
                        }
                        else
                        {
                            tm_User.Pwd = Encryption.Encrypt("");
                        }

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                        tm_User.TransType = "User";
                        tm_User.CreatedDate = dtModified;
                        tm_User.CreatedUser = model._UserId;
                        tm_User.ModifiedDate = dtModified;
                        tm_User.ModifiedUser = model._UserId; 

                        tm_User.ModifiedPassDate = dtModified;

                        String keyValue;
                        keyValue = DbProvider.dbApp.Insert(tm_User).ToString();

                        Detail_ChooseAuthDepartments(model._UserId, model.AuthDepartmentTicks_, int.Parse(keyValue));

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_User), "add", keyValue);
                    }

                    scope.Complete();
                }
            }
        }

        public void Update(UserModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_User), "update", keyValue);

                    Tm_User tm_User = DbProvider.dbApp.SingleOrDefault<Tm_User>((Object)model.Id);

                    if (tm_User != null)
                    {
                        var exceptColumns = new string[] { "Id", "Pwd" };

                        CopyProperty.CopyProperties(model, tm_User, false, exceptColumns);

                        if (model.isSetEmailPassword_ == true)
                        {
                            tm_User.EmailPassword = Encryption.Encrypt(model.EmailPassword_);
                        }

                        if (model.isSetPassword == true)
                        {
                            tm_User.Pwd = Encryption.Encrypt(model.Password == null ? "" : model.Password);
                        }

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_User.ModifiedDate = dtModified;
                        tm_User.ModifiedUser = model._UserId;

                        if (model.isSetPassword == true)
                        { 
                            tm_User.ModifiedPassDate = dtModified;
                        }

                        DbProvider.dbApp.Update(tm_User, tm_User.getModifiedColumns().Keys);

                        Detail_ChooseAuthDepartments(model._UserId, model.AuthDepartmentTicks_, int.Parse(keyValue));

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_User), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Delete(UserModel model)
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

                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_User), "delete", id.ToString());

                    DbProvider.dbApp.Delete<Tm_User>((Object)id);

                   

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_User), "delete", id.ToString());

                    scope.Complete();
                }

            }
        }

        public UserModel GetNewModel()
        {
            UserModel model = new UserModel();
            model.isSetPassword = true;
            model.ListAuthDepartment_ = GetAuthDepartmentsById(0);

            return model;
        }

        public UserModel GetById(int id = 0)
        {
            UserModel model = null;
            if (id != 0)
            {

                Tm_User tm_User;
                tm_User = DbProvider.dbApp.SingleOrDefault<Tm_User>((Object)id);

                if (tm_User != null)
                {
                    model = new UserModel();
                    CopyProperty.CopyProperties(tm_User, model, false);

                    model.ListAuthDepartment_ = GetAuthDepartmentsById(id);
                }
                
            }

            return model;
        }

        public UserModel NavFirst()
        {
            UserModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_User T0 ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById((Id.HasValue ? Id.Value : 0));

            return model;

        }

        public UserModel NavPrevious(int id = 0)
        {
            UserModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_User T0 WHERE T0.Id<@Id ORDER BY T0.Id DESC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            if (Id != null)
            {

                model = this.GetById((Id.HasValue ? Id.Value : 0));
            }
            else
            {
                model = this.NavFirst();
            }

            return model;
        }

        public UserModel NavNext(int id = 0)
        {
            UserModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_User T0 WHERE T0.Id>@Id ORDER BY T0.Id ASC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            if (Id != null)
            {
                model = this.GetById((Id.HasValue ? Id.Value : 0));
            }

            else
            {
                model = model = this.NavLast();
            }


            return model;

        }

        public UserModel NavLast()
        {
            UserModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_User T0 ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById((Id.HasValue ? Id.Value : 0));

            return model;

        }

        public bool Detail_ChooseAuthDepartments(int UserId, string[] data, long Id)
        {
            using (var scope = DbProvider.dbApp.GetTransaction())
            {

                string sqlWhere;
                if (data == null)
                {
                    sqlWhere = "";
                }
                else if (data.Length == 0)
                {
                    sqlWhere = "";
                }
                else
                {
                    for (var i = 0; i < data.Length; i++)
                    {
                        data[i] = "'" + data[i].Replace("'", "''") + "'";
                    }

                    sqlWhere = string.Join(",", data);
                }

                DbProvider.dbApp.Execute(";EXEC [SpUser_ChooseAuthDepartments] @0,@1,@2", UserId, Id, sqlWhere);


                scope.Complete();
            }

            return true;

        }

        public List<User_AuthDepartmentModel> GetAuthDepartmentsById(long Id)
        {
            string ssql = "";

            ssql = "SELECT @Id AS Id, T1.DetId, T0.OcrCode AS DepartmentCode, ISNULL(T1.IsTick,'N') AS IsTick, T0.OcrCode AS DepartmentCode_,T0.OcrName AS DepartmentName_  "
                          + " FROM [{0}].DBO.OOCR T0   (NOLOCK)   "
                          + " LEFT JOIN Tm_User_AuthDepartment T1  ON T0.OcrCode=T1.DepartmentCode AND T1.Id=@Id "
                          + " INNER JOIN [{0}].DBO.OPRC T2   (NOLOCK)  ON T0.OcrCode=T2.PrcCode   "
                          + " WHERE T0.DimCode=4 ";
            ssql = string.Format(ssql, DbProvider.dbSap_Name);

            var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        Id = Id
                    }
                );

            return DbProvider.dbApp.Fetch<User_AuthDepartmentModel>(sql);
        }

    }

    #endregion

}