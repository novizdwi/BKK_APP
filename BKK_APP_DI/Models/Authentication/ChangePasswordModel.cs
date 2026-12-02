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

namespace Models.Authentication.ChangePassword
{

    #region Models

    public class ChangePasswordModel
    {

        public int UserId { get; set; }


        public string IsPassExpired { get; set; }

        [Required(ErrorMessage = "required")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "required")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "required")]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "The Adminpass you entered do not match")]
        public string NewPassword_Confirm { get; set; }



    }
    #endregion

    #region Services

    public class ChangePasswordService
    {

        public void ChangePassword(ChangePasswordModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    if (model.NewPassword != model.NewPassword_Confirm)
                    {
                        throw new Exception("[VALIDATION]-The Adminpass you entered do not match");
                    }


                    string ssql = "SELECT COUNT(*) AS IDU "
                                + " FROM Tm_User T0 "
                                + " WHERE T0.Id=@UserId AND T0.Pwd=@Pwd ";

                    var sql = PetaPoco.Sql.Builder
                        .Append(ssql,
                        new
                        {
                            UserId = model.UserId,
                            Pwd = Encryption.Encrypt(model.OldPassword)
                        }
                    );


                    if (DbProvider.dbApp.ExecuteScalar<long>(sql) <= 0)
                    {
                        throw new Exception("[VALIDATION]-Old Adminpass not valid");
                    }


                    SpNotif.SpSysTransNotif(model.UserId,"before", typeof(Tm_User), "changePassword", model.UserId.ToString());

                    Tm_User tm_User = DbProvider.dbApp.SingleOrDefault<Tm_User>((Object)model.UserId);
                    if (tm_User != null)
                    {
                        tm_User.Pwd = Encryption.Encrypt(model.NewPassword);

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");
                        tm_User.ModifiedPassDate = dtModified;

                        DbProvider.dbApp.Update(tm_User, tm_User.getModifiedColumns().Keys);

                        SpNotif.SpSysTransNotif(model.UserId, "after", typeof(Tm_User), "changePassword", tm_User.Id.ToString());
                    }

                    scope.Complete();
                }
            }
        }

    }

    #endregion

}