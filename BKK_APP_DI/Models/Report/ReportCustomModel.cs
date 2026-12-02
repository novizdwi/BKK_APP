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
using Models._CrystalReport;

namespace Models.Report.ReportCustom
{

    #region Models


    public static class ReportCustomGetList
    {

        public static DataTable GetDataTable(string Sql, int userId)
        {

            var Query_Sql = Sql;

            Query_Sql = Query_Sql.Replace("{DbSap}", DbProvider.dbSap_Name);
            Query_Sql = Query_Sql.Replace("{UserId}", userId.ToString());

            var ssql = PetaPoco.Sql.Builder
                     .Append(Query_Sql, new { UserId = userId }
                 );
            return PetaPocoIduSqlRsExtensionsAppReadonly.IduGetDataTable(ssql);
        }


    }

    public class ReportCustomModel
    {
        public int _UserId { get; set; }

        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string SortCode { get; set; }

        public List<ReportCustom_ReportNameModel> ListReportNames_ { get; set; }

    }

    public class ReportCustom_ReportNameModel
    {
        public int Id { get; set; }
        public string ReportName { get; set; }
    }

    public class ReportCustom_ReportModel
    {

        public int Id { get; set; }

        public string ReportName { get; set; }

        public string Description { get; set; }

        public Guid? Uid { get; set; }

        public string OutputType { get; set; }

        public string IsActive { get; set; }

        public List<ReportCustom_Report_ParamModel> ListParams_ = new List<ReportCustom_Report_ParamModel>();



    }


    public class ReportCustom_Report_ParamModel
    {

        public int? Id { get; set; }

        public int? DetId { get; set; }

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

    #endregion

    #region Services

    public class ReportCustomService
    {

        public List<ReportCustomModel> GetModels(int UserId)
        {
            string where1 = "";
            string where2 = "";
            string ssql = "";

            if (GeneralGetList.GetIsAdmin(UserId) != "Y")
            {

                where1 = " WHERE T1.UserId=@UserId ";
                where2 = " WHERE T2.Id=@UserId ";
                ssql = @"
                            SELECT T0.Id AS GroupId, T0.GroupName AS GroupName, T0.SortCode,
                                    T1.Id, T1.ReportName 
                            FROM Tm_ReportGroup T0  
                            INNER JOIN 
                                (
                                     /* Report Group */
                                    SELECT T0.Id, T0.GroupId, T0.ReportName 
                                    FROM Tm_Report T0   
                                    INNER JOIN 
	                                    (
	                                    SELECT DISTINCT   T0.Id
	                                    FROM (
		                                        SELECT T2.Id
		                                        FROM Tm_ReportGroup T0   
		                                        INNER JOIN Tm_ReportGroup_User T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y' 
                                                INNER JOIN Tm_Report T2 ON T0.Id=T2.GroupId 
		                                        {0} 
		                                        UNION   
		                                        SELECT T3.Id
		                                        FROM Tm_ReportGroup T0   
		                                        INNER JOIN Tm_ReportGroup_Role T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                        INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
                                                INNER JOIN Tm_Report T3 ON T0.Id=T3.GroupId 
		                                        {1}   
	                                        ) T0 
	                                    ) T1 ON T0.Id=T1.Id
                                    WHERE T0.IsActive='Y'  
                                    UNION 
                                    /* Report */
                                    SELECT T0.Id, T0.GroupId, T0.ReportName 
                                    FROM Tm_Report T0   
                                    INNER JOIN 
	                                    (
	                                    SELECT DISTINCT   T0.Id
	                                    FROM (
		                                        SELECT T0.Id
		                                        FROM Tm_Report T0   
		                                        INNER JOIN Tm_Report_User T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                        {0} 
		                                        UNION   
		                                        SELECT T0.Id
		                                        FROM Tm_Report T0   
		                                        INNER JOIN Tm_Report_Role T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                        INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
		                                        {1}   
	                                        ) T0 
	                                    ) T1 ON T0.Id=T1.Id
                                    WHERE T0.IsActive='Y'  
                                ) T1 ON T0.Id=T1.GroupId 
                                ORDER BY T0.SortCode, T0.Id, T1.ReportName, T1.Id ";
                ssql = string.Format(ssql, where1, where2);

                var sql = PetaPoco.Sql.Builder
                    .Append(ssql,
                    new
                    {
                        UserId = UserId
                    }
                );
                var models = DbProvider.dbApp.FetchOneToMany<ReportCustomModel, ReportCustom_ReportNameModel>(x => x.GroupId, sql);
                return models;
            }
            else
            {
                ssql = @"
                            SELECT T0.Id AS GroupId, T0.GroupName AS GroupName, T0.SortCode,
                                    T1.Id, T1.ReportName 
                            FROM Tm_ReportGroup T0  
                            INNER JOIN 
                                (
                                    SELECT T0.Id, T0.GroupId, T0.ReportName 
                                    FROM Tm_Report T0   
                                    WHERE T0.IsActive='Y' 
                                ) T1 ON T0.Id=T1.GroupId 
                                ORDER BY T0.SortCode, T0.Id, T1.ReportName, T1.Id ";
                ssql = string.Format(ssql, where1, where2);

                var sql = PetaPoco.Sql.Builder
                    .Append(ssql 
                );
                var models = DbProvider.dbApp.FetchOneToMany<ReportCustomModel, ReportCustom_ReportNameModel>(x => x.GroupId, sql);
                return models;

            } 
           
        }


        public ReportCustom_ReportModel GetReportCustom_Report(int id = 0)
        {

            string ssql1 = @"SELECT T0.Id, T0.ReportName, T0.Description, T0.Uid, T0.OutputType, T0.IsActive  
                            FROM Tm_Report T0     
                            WHERE T0.Id=@Id";

            var sql1 = PetaPoco.Sql.Builder
                  .Append(ssql1,
                  new
                  {
                      Id = id
                  }
              );

            ReportCustom_ReportModel reportModel;
            reportModel = DbProvider.dbApp.SingleOrDefault<ReportCustom_ReportModel>(sql1);

            if (reportModel != null)
            {
                string ssql2 = @"SELECT T0.*  
                                FROM Tm_Report_Param T0    
                                WHERE T0.Id=@Id
                                ORDER BY T0.SortCode, T0.DetId  ";

                var sql2 = PetaPoco.Sql.Builder
                     .Append(ssql2,
                     new
                     {
                         Id = id
                     }
                 );

                var report_ParamModels = DbProvider.dbApp.Fetch<ReportCustom_Report_ParamModel>(sql2);

                if (report_ParamModels == null)
                {
                    report_ParamModels = new List<ReportCustom_Report_ParamModel>();
                }

                reportModel.ListParams_ = report_ParamModels;

            }


            return reportModel;
        }


    }

    #endregion

}