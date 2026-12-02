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

namespace Models._LoginApproval
{

    #region Models

    public class LoginApprovalModel
    {

        [Required(ErrorMessage = "required")]
        public string LoginApproval_UserName { get; set; }

        [Required(ErrorMessage = "required")]
        public string LoginApproval_Pwd { get; set; }

        [Required(ErrorMessage = "required")]
        public string LoginApproval_Notes { get; set; }

        [Required(ErrorMessage = "required")]
        public string LoginApproval_FormCode { get; set; }

    }



    #endregion

    #region Services

    public class LoginApprovalService
    {
        public bool GetCheckFormApproval(string UserName, string Pwd, string FormCode)
        {
            var loginModel = new Models.Authentication.Login.LoginModel();
            loginModel.UserName = UserName;
            loginModel.Pwd = Pwd;

            var loginService = new Models.Authentication.Login.LoginService();
            if (!loginService.Login(loginModel))
            {
                throw new Exception(string.Format("[VALIDATION] {0}", "LoginApproval fail"));
            }
            else
            {
                var model = loginService.GetLoginInfo(loginModel.UserName);

                string where1 = "";
                string where2 = "";
                string ssql = "";

                //if (GeneralGetList.GetIsAdmin(model.UserId) != "Y")
                //{

                where1 = " WHERE T1.UserId=@UserId  AND T0.FormCode=@FormCode ";
                where2 = " WHERE T2.Id=@UserId AND T0.FormCode=@FormCode ";
                ssql = @"                           
                                SELECT TOP 1 T0.Id 
                                FROM Tm_Approval T0   
                                INNER JOIN 
	                                (
	                                SELECT DISTINCT   T0.Id
	                                FROM (
		                                SELECT T0.Id
		                                FROM Tm_Approval T0   
		                                INNER JOIN Tm_Approval_User T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                {0} 
		                                UNION   
		                                SELECT T0.Id
		                                FROM Tm_Approval T0   
		                                INNER JOIN Tm_Approval_Role T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
		                                {1}   
	                                ) T0 
	                                ) T1 ON T0.Id=T1.Id
                                WHERE T0.IsActive='Y' 
                               ";
                ssql = string.Format(ssql, where1, where2);

                var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        UserId = model.UserId,
                        FormCode = FormCode
                    }
                );
                var temp = DbProvider.dbApp.ExecuteScalar<int?>(sql);
                if (temp.HasValue)
                {
                    return true;
                }
                else
                {
                    throw new Exception(string.Format("[VALIDATION] {0}", "Tidak punya hak akses"));
                }

                //                }
                //                else
                //                {
                //                    ssql = @" 
                //                                SELECT  TOP 1 T0.Id 
                //                                FROM Tm_Approval T0   
                //                                WHERE T0.IsActive='Y' AND T0.FormCode=@0 
                //                                  ";
                //                    //ssql = string.Format(ssql, where1, where2);

                //                    var sql = PetaPoco.Sql.Builder
                //                        .Append(ssql, FormCode
                //                    );
                //                    var temp = DbProvider.dbApp.ExecuteScalar<int?>(sql);
                //                    if (temp.HasValue)
                //                    {
                //                        return true;
                //                    }
                //                    else
                //                    {
                //                        throw new Exception(string.Format("[VALIDATION] {0}", "Tidak punya hak akses"));
                //                    }
                //                }

            }

        }
    }

    #endregion

}