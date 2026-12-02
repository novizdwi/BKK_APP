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
using SAPbobsCOM;

namespace Models._Utils
{


    public static class GeneralGetList
    {

        #region model
        public class DepartmentSortCode
        {
            public string PrcCode { set; get; }
            public string PrcName { set; get; }
            public string GrpCode { set; get; }
        }
        #endregion

        public static DataTable GetList(string strType)
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.Code, T0.Name  FROM Ts_List T0   WHERE T0.[Type]=@0 ORDER BY T0.[Sort] ", strType
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetList(string strType, string strCategory)
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.Code, T0.Name  FROM Ts_List T0   WHERE T0.[Type]=@0 AND T0.Category=@1 ORDER BY T0.[Sort] ", strType, strCategory
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetCashFlowList()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT CFWId AS CFWId, CFWName AS CFWName FROM [" + DbProvider.dbSap_Name + "].DBO.OCFW (NOLOCK) WHERE Postable='Y' ");
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetCurrencies()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT CurrCode AS CurCode, CurrName AS CurName FROM [" + DbProvider.dbSap_Name + "].DBO.OCRN (NOLOCK)  "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetExpenses()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT Id, ExpenseName FROM Tm_Expense  "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }
 

        public static DataTable GetRoles()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.Id, T0.RoleName FROM Tm_Role T0   ORDER BY T0.RoleName ASC "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

       


        //public static DataTable GetEmployees()
        //{
        //    var ssql = PetaPoco.Sql.Builder
        //        .Append("SELECT T0.empID AS empID,T0.ExtEmpNo, T0.firstName AS firstName, T0.lastName AS lastName, T0.middleName AS middleName  ")
        //        .Append("FROM [" + DbProvider.dbSap_Name + "].dbo.OHEM T0  (NOLOCK)  ") 
        //        .Append("ORDER BY T0.firstName, T0.lastName, T0.middleName "
        //       );

        //    return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        //}

        public static DataTable GetEmployees()
        {
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT T0.PrcCode AS PrcCode,T0.PrcName AS PrcName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].dbo.OPRC T0  (NOLOCK)  ")
                .Append("WHERE T0.DimCode='5' AND ISNULL(T0.Locked,'')='N' ")
                .Append("ORDER BY T0.PrcCode, T0.PrcName "
               );

            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetBranches()
        {
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT T0.PrcCode AS PrcCode,T0.PrcName AS PrcName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].dbo.OPRC T0  (NOLOCK)  ")
                .Append("WHERE T0.DimCode='3' AND ISNULL(T0.Locked,'')='N' ")
                .Append("ORDER BY T0.PrcCode, T0.PrcName "
               );

            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetDepartments()
        {
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT T0.PrcCode AS PrcCode,T0.PrcName AS PrcName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].dbo.OPRC T0  (NOLOCK)  ")
                .Append("WHERE T0.DimCode='4' AND ISNULL(T0.Locked,'')='N' ")
                .Append("ORDER BY T0.PrcCode, T0.PrcName ");

            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetWarehouses()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.WhsCode AS WhsCode, T0.WhsName FROM [" + DbProvider.dbSap_Name + "].dbo.OWHS T0  (NOLOCK)  "+
                     "ORDER BY  T0.WhsCode"
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }
        public static DataTable GetEventWarehouses()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.WhsCode AS WhsCode, T0.WhsName FROM [" + DbProvider.dbSap_Name + "].dbo.OWHS T0  (NOLOCK)  "+
                     "WHERE T0.WhsCode IN ('O-18', 'O-22') " +
                     "ORDER BY  T0.WhsCode"
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetCurCode()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.CurrCode AS CurrCode, T0.CurrName FROM [" + DbProvider.dbSap_Name + "].dbo.OCRN T0  (NOLOCK)  ORDER BY  T0.CurrCode"
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        } 


        public static DataTable GetLayoutForms()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.LayoutFormCode, T0.LayoutFormName FROM Ts_LayoutForm T0   ORDER BY T0.Sort ASC"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetApprovalForms()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.LayoutFormCode, T0.LayoutFormName FROM Ts_LayoutForm T0 WHERE T0.LayoutFormCode IN ('TicketArInvoice','HotelArInvoice','DocArInvoice','OtherArInvoice','TourArInvoice')   ORDER BY T0.Sort ASC"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetReportGroups()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.Id, T0.GroupName FROM Tm_ReportGroup T0   ORDER BY T0.SortCode, T0.Id"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetQueryGroups()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.Id, T0.GroupName FROM Tm_QueryGroup T0   ORDER BY T0.SortCode, T0.Id"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetAlertGroups()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.Id, T0.GroupName FROM Tm_AlertGroup T0   ORDER BY T0.SortCode, T0.Id"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }


        public static DataTable GetCoas()
        {
            

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.AcctCode, T0.AcctName, T0.AcctCode AS AcctCodeFormat  FROM [" + DbProvider.dbSap_Name + "].dbo.OACT T0  (NOLOCK)  "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        } 

        public static DataTable GetTermOfPays()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.GroupNum, T0.PymntGroup, ISNULL(T0.ExtraMonth,0) AS ExtraMonth, ISNULL(T0.ExtraDays,0) AS ExtraDays FROM [" + DbProvider.dbSap_Name + "].dbo.OCTG T0  (NOLOCK) "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetInventoryTypes()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.Code, T0.Name FROM Tm_GeneralSetting_Inventory T0"
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }


        public static string GetUserNameByUserId(int userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.UserName,'') AS UserName FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetUserNameByUserId(int? userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.UserName,'') AS UserName FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetUserNameByUserId(SAPbobsCOM.Company company, int userId)
        {
            return SapCompany.RetRstField(company, "SELECT TOP 1 ISNULL(T0.UserName,'') AS UserName FROM [" + DbProvider.dbApp_Name + "].DBO.Tm_User T0   WHERE T0.Id=" + userId.ToString());
        }

        public static string GetEmailByUserId(int? userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.Email,'') AS Email FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetEmailByUserId(SAPbobsCOM.Company company, int? userId = 0)
        {
            return SapCompany.RetRstField(company, "SELECT TOP 1 ISNULL(T0.Email,'') AS Email FROM [" + DbProvider.dbApp_Name + "].DBO.Tm_User T0   WHERE T0.Id=" + userId.ToString());
        }


        public static string GetEmailPasswordByUserId(int? userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.EmailPassword,'') AS EmailPassword FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetEmailPasswordByUserId(SAPbobsCOM.Company company, int? userId = 0)
        {
            return SapCompany.RetRstField(company, "SELECT TOP 1 ISNULL(T0.EmailPassword,'') AS EmailPassword FROM [" + DbProvider.dbApp_Name + "].DBO.Tm_User T0   WHERE T0.Id=" + userId.ToString());
        }

        public static string GetAuthDepartmentByUserId(int userId)
        {
            string ssql = @"SELECT ISNULL( STUFF(
                                (
                                SELECT  ', ' + CAST(''''+T0.DepartmentCode+'''' AS VARCHAR(MAX))
                                FROM (
	                                SELECT TOP 1 ISNULL(T0_.DepartmentCode,'') AS DepartmentCode 
	                                FROM Tm_User T0_ 
                                    WHERE T0_.Id=@0
	                                UNION  
	                                SELECT ISNULL(T0_.DepartmentCode,'') AS DepartmentCode 
	                                FROM Tm_User_AuthDepartment T0_ 
                                    WHERE T0_.Id=@0 AND T0_.IsTick='Y'
                                ) T0 
                                FOR XML PATH(''), TYPE 
		                                ).value('.','varchar(max)') 
		                                ,1,2, '' 
	                                ),'') AS Corp ";

            return DbProvider.dbApp.ExecuteScalar<string>(ssql, userId);
        }


        public static string GetFormTransAuthorize(int userId, string formCode)
        {

            int? roleId = DbProvider.dbApp.ExecuteScalar<int?>("SELECT TOP 1 ISNULL(T0.RoleId,0) AS RoleId FROM Tm_User T0   WHERE T0.Id=@0", userId);
            string roleName = DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.RoleName,'') AS RoleName FROM Tm_Role T0   WHERE T0.Id=@0", roleId);

            if (GetIsAdmin(roleName) == "Y")
            {
                return "All";
            }

            //All Form
            if (DbProvider.dbApp.ExecuteScalar<string>("SELECT T0.IsAccess FROM Tm_Role_Auth T0   WHERE T0.Id=@0 AND T0.MenuCode=@1 ", roleId, formCode + "/Detail#All") == "Y")
            {
                return "All";
            }

            //Department
            else if (DbProvider.dbApp.ExecuteScalar<string>("SELECT T0.IsAccess FROM Tm_Role_Auth T0   WHERE T0.Id=@0 AND T0.MenuCode=@1 ", roleId, formCode + "/Detail#Dep") == "Y")
            {
                return "Department";
            }

            //User
            else if (DbProvider.dbApp.ExecuteScalar<string>("SELECT T0.IsAccess FROM Tm_Role_Auth T0   WHERE T0.Id=@0 AND T0.MenuCode=@1 ", roleId, formCode + "/Detail#User") == "Y")
            {
                return "User";
            }


            else
            {
                return "";
            }
        }

        
 

        public static Sql GetFormTransAuthorizeSqlWhere(int userId, string formCode, string aliasTable)
        {
            string formAuthorize = GetFormTransAuthorize(userId, formCode);


            Sql ssql = new Sql();

            ssql.Append("");

            if (formAuthorize == "All")
            {
                ssql.Append("");
            }

            else if (formAuthorize == "Department")
            {
                string department = GeneralGetList.GetAuthDepartmentByUserId(userId);

                if (!string.IsNullOrEmpty(department))
                {
                    ssql.Append(" AND " + aliasTable + ".DepartmentCode IN (" + department + ") ");
                }
                else
                {
                    ssql.Append(" AND 1=0 ");
                }
            }

            else if (formAuthorize == "User")
            {
                ssql.Append(" AND ( " + aliasTable + ".CreatedUser=@0 ) ", userId); ;
            }
            else
            {
                ssql.Append(" AND (1=0) ");
            }

            return ssql;
        }


        //mendapatkan semua url : punya authorize ke form tertentu atau tidak
        public static DataTable GetMenuUrls(int userId)
        {
            string ssql = @"SELECT DISTINCT T3.Url
                            FROM Tm_User T0   
                            INNER JOIN Tm_Role T1   ON T0.RoleId=T1.Id 
                            INNER JOIN Tm_Role_Auth T2   ON T1.Id=T2.Id AND T2.IsAccess='Y' 
                            INNER JOIN Ts_Menu T3   ON T2.MenuCode=T3.MenuCode AND T3.Url LIKE '%/Detail' 
                            WHERE T0.Id=@0";

            var sql = PetaPoco.Sql.Builder
                   .Append(ssql, userId
               );

            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(sql);

        }


        public static string GetValue(Sql sql)
        {
            var s = DbProvider.dbApp.SingleOrDefault<string>(sql);

            return s;
        }

        public static DataTable GetDataTable(Sql sql)
        {
            var s = PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(sql);

            return s;
        }

        public static DataSet GetDataSet(Sql sql)
        {
            var s = PetaPocoIduSqlRsExtensionsApp.IduGetDataSet(sql);

            return s;
        }

        public static DataTable ExpandoToDataTable(this IEnumerable<dynamic> items)
        {
            var data = items.ToArray();
            if (data.Count() == 0) return null;

            var dt = new DataTable();
            foreach (var key in ((IDictionary<string, object>)data[0]).Keys)
            {
                dt.Columns.Add(key);
            }
            foreach (var d in data)
            {
                dt.Rows.Add(((IDictionary<string, object>)d).Values.ToArray());
            }
            return dt;
        }


        //Method to convert Datatable to JSON array
        public static string DatatableToJson(DataTable dt)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return serializer.Serialize(rows);
        }

        //Method to convert Datatable to JSON array
        public static List<Dictionary<string, object>> DatatableToObject(DataTable dt)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        } 

        public static decimal? GetCurRate(string CurCode, DateTime RateDate)
        {

            string localCurCode = DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.MainCurncy,'') AS MainCurncy FROM [" + DbProvider.dbSap_Name + "].DBO.OADM T0  (NOLOCK) ");

            if (CurCode == "IDR")
            {
                return 1;
            }
            else
            {
                var curRate = DbProvider.dbApp.ExecuteScalar<decimal?>("SELECT ISNULL(T0.Rate,0) AS Rate FROM [" + DbProvider.dbSap_Name + "].DBO.ORTT T0  (NOLOCK)  WHERE T0.Currency=@0 AND T0.RateDate=@1 ", CurCode, RateDate);
                if (curRate.HasValue)
                {
                    if (curRate.Value == 0)
                    {
                        curRate = null;
                    }
                }

                return curRate;
            }


        }

       

        public static bool GetAuthAction(int userId, string url)
        {
            string ssql = @"SELECT DISTINCT T0.Id
                                        FROM Tm_User T0   
                                        INNER JOIN Tm_Role T1   ON T0.RoleId=T1.Id 
                                        INNER JOIN Tm_Role_Auth T2   ON T1.Id=T2.Id AND T2.IsAccess='Y' 
                                        INNER JOIN Ts_Menu T3   ON T2.MenuCode=T3.MenuCode AND T3.Url = @1 
                                        WHERE T0.Id=@0";


            int? id = DbProvider.dbApp.ExecuteScalar<int?>(ssql, userId, url);
            if (id.HasValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string GetCustomerNameByCustomerCode(string CustomerCode)
        {
            string customerName = DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.CardName,'') AS CustomerName FROM [" + DbProvider.dbSap_Name + "].DBO.OCRD T0 (NOLOCK) WHERE T0.CardCode=@0", CustomerCode);

            return customerName;
        }

        public static string GetIsAdmin(int userId)
        {
            int? roleId = DbProvider.dbApp.ExecuteScalar<int?>("SELECT TOP 1 ISNULL(T0.RoleId,0) AS RoleId FROM Tm_User T0   WHERE T0.Id=@0", userId);
            string roleName = DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.RoleName,'') AS RoleName FROM Tm_Role T0   WHERE T0.Id=@0", roleId);
            return GetIsAdmin(roleName);
        }


        public static string GetIsAdmin(string roleName)
        {
            if ((roleName.ToLower() == "admin") || (roleName.ToLower() == "administrator"))
            {
                return "Y";
            }
            else
            {
                return "N";
            }

        }

        public static List<DepartmentSortCode> GetDepartmentSortCodes(int userId = 0)
        {
            string ssql = "";

            ssql = "SELECT T0.PrcCode AS PrcCode, T0.PrcName AS PrcName, T0.GrpCode AS GrpCode "
                          + " FROM [{0}].DBO.OPRC T0   (NOLOCK)   "
                          + " WHERE T0.DimCode = 4 AND T0.Active = 'Y' AND ISNULL(T0.Locked,'N') <> 'Y'  "
                          + " AND (EXISTS(SELECT T1.Id FROM Tm_User T1 WHERE T1.Id=@Id AND T1.DepartmentCode=T0.PrcCode) "
                          + " OR EXISTS(SELECT T1.Id FROM Tm_User_AuthDepartment T1 WHERE T1.Id=@Id AND T1.DepartmentCode=T0.PrcCode AND ISNULL(T1.IsTick,'')='Y') ) "
                          + " ORDER BY T0.GrpCode  ";
            ssql = string.Format(ssql, DbProvider.dbSap_Name);

            var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        Id = userId
                    }
                );
            
            return DbProvider.dbApp.Fetch<DepartmentSortCode>(sql);

        }

        public static string GetUserDepartmentByUserId(int userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.DepartmentCode,'') AS DepartmentCode FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetUserOutletByUserId(int userId)
        {
            return DbProvider.dbApp.ExecuteScalar<string>("SELECT TOP 1 ISNULL(T0.Outlet,'') AS Outlet FROM Tm_User T0   WHERE T0.Id=@0", userId);
        }

        public static string GetDepartmentCode(SAPbobsCOM.Company company, string tblName, string id)
        {
            return SapCompany.RetRstField(company, "SELECT TOP 1 ISNULL(T0.DepartmentCode,'') AS DepartmentCode FROM [" + DbProvider.dbApp_Name + "].DBO." + tblName + " T0   WHERE T0.Id=" + id.ToString());
        }
        public static DataTable GetObjectApprovals()
        {

            var ssql = PetaPoco.Sql.Builder
                   .Append("SELECT T0.ObjectCode, T0.ObjectName FROM Ts_ObjectApproval T0   ORDER BY T0.Sort ASC"
               );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetApprovalStages()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT T0.Id, T0.StageName FROM Tm_ApprovalStage T0   ORDER BY T0.StageName ASC "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

        public static DataTable GetUsers()
        {
            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT -1 AS Id, '--ALL--' AS UserName  UNION ALL SELECT T0.* FROM (SELECT TOP 100 PERCENT T0.Id, T0.UserName FROM Tm_User T0   ORDER BY T0.UserName ASC) T0 "
                 );
            return PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssql);
        }

    }


     

}
