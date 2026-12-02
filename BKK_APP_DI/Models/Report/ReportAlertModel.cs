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

namespace Models.Report.ReportAlert
{

    #region Models

    public class ReportAlertModel
    {
        public int _UserId { get; set; }

        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string SortCode { get; set; }

        public List<ReportAlert_AlertNameModel> ListAlertNames_ { get; set; }


    }

    public class ReportAlert_AlertNameModel
    {
        public int Id { get; set; }
        public string AlertName { get; set; }
    }

    #endregion

    #region Services

    public class ReportAlertService
    {
        public List<ReportAlertModel> GetModels(int UserId)
        {
            string ssql = @" 
                            SELECT T0.Id AS GroupId, T0.GroupName AS GroupName, T0.SortCode,
                                    T1.Id, T1.AlertName 
                            FROM Tm_AlertGroup T0  
                            INNER JOIN 
                                (
                                    SELECT T0.Id, T0.GroupId, T0.AlertName  
                                    FROM Tm_Alert T0    
                                    INNER JOIN 
	                                    (
	                                    SELECT DISTINCT   T0.Id
	                                    FROM (
		                                    SELECT T0.Id
		                                    FROM Tm_Alert T0   
		                                    INNER JOIN Tm_Alert_User T1   ON T0.Id=T1.Id   AND ISNULL(T1.IsTick,'N')='Y'
		                                    WHERE T1.UserId=@UserId
		                                    UNION   
		                                    SELECT T0.Id
		                                    FROM Tm_Alert T0   
		                                    INNER JOIN Tm_Alert_Role T1   ON T0.Id=T1.Id   AND ISNULL(T1.IsTick,'N')='Y'
		                                    INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
		                                    WHERE T2.Id=@UserId  
	                                    ) T0 
	                                    ) T1 ON T0.Id=T1.Id
                                    WHERE T0.IsActive='Y' 
                                 ) T1 ON T0.Id=T1.GroupId 
                                ORDER BY T0.SortCode, T0.Id ";

            var sql = PetaPoco.Sql.Builder
                  .Append(ssql,
                  new
                  {
                      UserId = UserId
                  }
              );

            var models = DbProvider.dbApp.FetchOneToMany<ReportAlertModel, ReportAlert_AlertNameModel>(x => x.GroupId, sql);

            return models;

        }

        //public ReportAlertModel GetNewModel(int UserId)
        //{
        //    ReportAlertModel model = new ReportAlertModel();
        //    model._UserId = UserId;
        //    model.ListAlertNames_ = GetReportAlert_AlertNames(UserId);

        //    return model;
        //}

//        public List<ReportAlert_AlertNameModel> GetReportAlert_AlertNames(int UserId)
//        {
//            string ssql = @"SELECT T0.*
//                            FROM Tm_Alert T0    
//                            INNER JOIN 
//	                            (
//	                            SELECT DISTINCT   T0.Id
//	                            FROM (
//		                            SELECT T0.Id
//		                            FROM Tm_Alert T0   
//		                            INNER JOIN Tm_Alert_User T1   ON T0.Id=T1.Id 
//		                            WHERE T1.UserId=@UserId
//		                            UNION   
//		                            SELECT T0.Id
//		                            FROM Tm_Alert T0   
//		                            INNER JOIN Tm_Alert_Role T1   ON T0.Id=T1.Id 
//		                            INNER JOIN Tm_User T2   ON T1.RoleId=T2.RoleId 
//		                            WHERE T2.Id=@UserId  
//	                            ) T0 
//	                            ) T1 ON T0.Id=T1.Id
//                            WHERE T0.IsActive='Y' ";

//            var sql = PetaPoco.Sql.Builder
//                .Append(ssql,
//                new
//                {
//                    UserId = UserId
//                }
//            );

//            return DbProvider.dbApp.Fetch<ReportAlert_AlertNameModel>(sql);
//        }

    }

    #endregion

}