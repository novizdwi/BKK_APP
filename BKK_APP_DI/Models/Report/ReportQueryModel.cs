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

namespace Models.Report.ReportQuery
{

    #region Models

    public static class ReportQueryGetList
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

    public class ReportQueryModel
    {
        public int _UserId { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string SortCode { get; set; }

        public List<ReportQuery_QueryNameModel> ListQueryNames_ { get; set; }


    }

    public class ReportQuery_QueryNameModel
    {
        public int Id { get; set; }
        public string QueryName { get; set; }
    }

    public class ReportQuery_QueryModel
    {

        public int Id { get; set; }

        public string QueryName { get; set; } 

        public string IsActive { get; set; }

        public List<ReportQuery_Query_ParamModel> ListParams_ = new List<ReportQuery_Query_ParamModel>();



    }


    public class ReportQuery_Query_ParamModel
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

    public class ReportQueryService
    {

        public List<ReportQueryModel> GetModels(int UserId)
        {
            string where1 = "";
            string where2 = "";
            string ssql = "";

            if (GeneralGetList.GetIsAdmin(UserId) != "Y")
            {
                where1 = " WHERE T1.UserId=@UserId ";
                where2 = " WHERE T2.Id=@UserId ";


                ssql = @" SELECT T0.Id AS GroupId, T0.GroupName AS GroupName, T0.SortCode,
                                        T1.Id, T1.QueryName 
                                FROM Tm_QueryGroup T0  
                                INNER JOIN 
                                    (
                                        /* Query Group */
                                        SELECT T0.Id, T0.QueryName, T0.GroupId
                                        FROM Tm_Query T0   
                                        INNER JOIN 
	                                        (
	                                        SELECT DISTINCT   T0.Id
	                                        FROM (
		                                            SELECT T2.Id
		                                            FROM Tm_QueryGroup T0   
		                                            INNER JOIN Tm_QueryGroup_User T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y' 
                                                    INNER JOIN Tm_Query T2 ON T0.Id=T2.GroupId 
		                                            {0} 
		                                            UNION   
		                                            SELECT T3.Id
		                                            FROM Tm_QueryGroup T0   
		                                            INNER JOIN Tm_QueryGroup_Role T1   ON T0.Id=T1.Id  AND ISNULL(T1.IsTick,'N')='Y'
		                                            INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
                                                    INNER JOIN Tm_Query T3 ON T0.Id=T3.GroupId 
		                                            {1}   
	                                            ) T0 
	                                        ) T1 ON T0.Id=T1.Id
                                        WHERE T0.IsActive='Y'  
                                        UNION 
                                        /* Query */
                                        SELECT T0.Id, T0.QueryName, T0.GroupId 
                                        FROM Tm_Query T0    
                                        INNER JOIN 
	                                        (
	                                        SELECT DISTINCT   T0.Id
	                                        FROM (
		                                        SELECT T0.Id
		                                        FROM Tm_Query T0   
		                                        INNER JOIN Tm_Query_User T1   ON T0.Id=T1.Id   AND ISNULL(T1.IsTick,'N')='Y'
		                                        {0}
		                                        UNION   
		                                        SELECT T0.Id
		                                        FROM Tm_Query T0   
		                                        INNER JOIN Tm_Query_Role T1   ON T0.Id=T1.Id   AND ISNULL(T1.IsTick,'N')='Y'
		                                        INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
		                                        {1} 
	                                        ) T0 
	                                        ) T1 ON T0.Id=T1.Id
                                        WHERE T0.IsActive='Y' 
                                    ) T1 ON T0.Id=T1.GroupId 
                                    ORDER BY T0.SortCode, T0.Id, T1.QueryName, T1.Id ";

                ssql = string.Format(ssql, where1, where2);

                var sql = PetaPoco.Sql.Builder
                  .Append(ssql,
                      new
                      {
                          UserId = UserId
                      }
                  );

                var models = DbProvider.dbApp.FetchOneToMany<ReportQueryModel, ReportQuery_QueryNameModel>(x => x.GroupId, sql);

                return models;
            }
            else
            {
                ssql = @"
                            SELECT T0.Id AS GroupId, T0.GroupName AS GroupName, T0.SortCode,
                                        T1.Id, T1.QueryName 
                            FROM Tm_QueryGroup T0  
                            INNER JOIN 
                                (
                                    SELECT T0.Id, T0.GroupId, T0.QueryName 
                                    FROM Tm_Query T0   
                                    WHERE T0.IsActive='Y' 
                                ) T1 ON T0.Id=T1.GroupId 
                                ORDER BY T0.SortCode, T0.Id, T1.QueryName, T1.Id ";
                ssql = string.Format(ssql, where1, where2);

                var sql = PetaPoco.Sql.Builder
                    .Append(ssql
                );
                var models = DbProvider.dbApp.FetchOneToMany<ReportQueryModel, ReportQuery_QueryNameModel>(x => x.GroupId, sql);
                return models;
            }

        }


        public ReportQuery_QueryModel GetReportQuery_Query(int id = 0)
        {

            string ssql1 = @"SELECT T0.Id, T0.QueryName,T0.IsActive  
                            FROM Tm_Query T0     
                            WHERE T0.Id=@Id";

            var sql1 = PetaPoco.Sql.Builder
                  .Append(ssql1,
                  new
                  {
                      Id = id
                  }
              );

            ReportQuery_QueryModel reportModel;
            reportModel = DbProvider.dbApp.SingleOrDefault<ReportQuery_QueryModel>(sql1);

            if (reportModel != null)
            {
                string ssql2 = @"SELECT T0.*  
                                FROM Tm_Query_Param T0    
                                WHERE T0.Id=@Id 
                                ORDER BY T0.SortCode, T0.DetId  ";

                var sql2 = PetaPoco.Sql.Builder
                     .Append(ssql2,
                     new
                     {
                         Id = id
                     }
                 );

                var report_ParamModels = DbProvider.dbApp.Fetch<ReportQuery_Query_ParamModel>(sql2);

                if (report_ParamModels == null)
                {
                    report_ParamModels = new List<ReportQuery_Query_ParamModel>();
                }

                reportModel.ListParams_ = report_ParamModels;

            }


            return reportModel;
        }

    }

    #endregion

}