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
using Models._Sap;

namespace Models.Authentication.Login
{

    #region Models

    public class LoginModel
    {

        [Required(ErrorMessage = "required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "required")]
        public string Pwd { get; set; }

    }

    public class LoginInfoModel
    {

        public int UserId { get; set; }

        public string UserName { get; set; }

        public string RoleName { get; set; }

        public string BranchCode { get; set; }

        public string BranchName { get; set; } 
        public string EmpCode { get; set; } 
        public string DepartmentCode { get; set; } 

        public string LastController { get; set; }

    }

    #endregion

    #region Services

    public class LoginService
    {

        public bool Login(LoginModel model)
        {
            string ssql = "SELECT COUNT(*) AS IDU "
                              + " FROM Tm_User T0 "
                              + " WHERE T0.UserName=@UserName AND T0.Pwd=@Pwd ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    UserName = model.UserName,
                    Pwd = Encryption.Encrypt(model.Pwd)
                }
            );

            if (DbProvider.dbApp.ExecuteScalar<long>(sql) <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }


        }

        public bool CheckPasswordExpired(string userName)
        {
            string ssql = @"SELECT COUNT(*) AS IDU
                            FROM Tm_GeneralSetting T1  
                            WHERE ISNULL(T1.ChangePassDays,0)<=0 
                            ";

            if (DbProvider.dbApp.ExecuteScalar<long>(ssql) > 0)
            {
                return false;
            }

             ssql = @"SELECT COUNT(*) AS IDU
                            FROM Tm_User T0 
                            INNER JOIN Tm_GeneralSetting T1 ON DATEADD(DAY,T1.ChangePassDays, T0.ModifiedPassDate)>GETDATE()
                            WHERE T0.UserName=@UserName
                            ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql,
                new
                {
                    UserName = userName
                }
            );

            if (DbProvider.dbApp.ExecuteScalar<long>(sql) <= 0)
            {
                return true; //jika sudah expired
            }
            else
            {
                return false; //jika belum expired
            }

        }

        public LoginInfoModel GetLoginInfo(string userName)
        {

            string ssql = "SELECT TOP 1 T0.Id AS UserId, T0.UserName AS UserName, ISNULL(T1.RoleName,'') AS RoleName, " +
                "ISNULL(T0.EmpCode,'') AS EmpCode, ISNULL(T0.BranchCode,'') AS BranchCode, ISNULL(T2.PrcName,'') AS BranchName, " +
                "ISNULL(T0.DepartmentCode,'') AS DepartementCode, T0.LastController "
                            + "  FROM Tm_User T0 "
                            + "  LEFT JOIN Tm_Role T1 ON T0.RoleId=T1.Id  "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T2 (NOLOCK) ON T2.DimCode=3 AND T0.BranchCode=T2.PrcCode "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T3 (NOLOCK) ON T3.DimCode=5 AND T0.EmpCode=T3.PrcCode "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T4 (NOLOCK) ON T4.DimCode=4 AND T0.DepartmentCode=T4.PrcCode "
                            //+ "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OHEM T3 (NOLOCK) ON T0.EmpId=T3.empID "
                            //+ "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OUDP T4 (NOLOCK) ON T3.dept=T4.Code "
                            + "  WHERE T0.UserName=@0 ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql, userName
            );

            var model = DbProvider.dbApp.SingleOrDefault<LoginInfoModel>(sql);


            return model;


        }

        public LoginInfoModel GetLoginInfo(int userId)
        {

            string ssql  = "SELECT TOP 1 T0.Id AS UserId, T0.UserName AS UserName, ISNULL(T1.RoleName,'') AS RoleName, " +
                "ISNULL(T0.EmpCode,'') AS EmpCode, ISNULL(T0.BranchCode,'') AS BranchCode, ISNULL(T2.PrcName,'') AS BranchName, " +
                "ISNULL(T0.DepartmentCode,'') AS DepartementCode, T0.LastController "
                            + "  FROM Tm_User T0 "
                            + "  LEFT JOIN Tm_Role T1 ON T0.RoleId=T1.Id  "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T2 (NOLOCK) ON T2.DimCode=3 AND T0.BranchCode=T2.PrcCode "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T3 (NOLOCK) ON T3.DimCode=5 AND T0.EmpCode=T3.PrcCode "
                            + "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OPRC T4 (NOLOCK) ON T4.DimCode=4 AND T0.DepartmentCode=T4.PrcCode "
                            //+ "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OHEM T3 (NOLOCK) ON T0.EmpId=T3.empID "
                            //+ "  LEFT JOIN [" + DbProvider.dbSap_Name.ToString() + "].dbo.OUDP T4 (NOLOCK) ON T3.dept=T4.Code "
                            + "  WHERE T0.Id=@0 ";

            var sql = PetaPoco.Sql.Builder
                .Append(ssql, userId
            );

            var model = DbProvider.dbApp.SingleOrDefault<LoginInfoModel>(sql);


            return model;


        }


        public bool CheckDbName()
        {
            string ssql = "";

            //dbSapName
            ssql = "SELECT DBO.[SpSysGetSapDb]() AS IDU ";
            var sql = PetaPoco.Sql.Builder
                   .Append(ssql 
               );
            var dbSapName = GeneralGetList.GetValue(sql);

            if (dbSapName != DbProvider.dbSap_Name)
            {
                return false;
            }

            //dbSapName
            ssql = "SELECT [{0}].DBO.[SpSysGetAppDb]() AS IDU ";
            ssql = string.Format(ssql, DbProvider.dbSap_Name);
              sql = PetaPoco.Sql.Builder
                   .Append(ssql
               );
            var dbAppName = GeneralGetList.GetValue(sql);

            if (dbAppName != DbProvider.dbApp_Name)
            {
                return false;
            }


            return true;
        }

        public bool CheckSapConnection()
        {
            SAPbobsCOM.Company oCompany = SAPCachedCompany.GetCompany();
            try
            {
                if (oCompany != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
            finally
            {
                SAPCachedCompany.Release(oCompany);
            }
        }

    }

    #endregion

}