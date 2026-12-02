using DevExpress.Data;
using DevExpress.Data.Filtering;
using DevExpress.Data.Linq;
using DevExpress.Data.Linq.Helpers;
using DevExpress.Web.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using Models;
using PetaPoco;

using Models._PetaPoco;
using Models._Utils;

namespace Models._Alert
{


    public class Alert_View__
    {
        public Tp_UserAlert Tp_UserAlert___ { get; set; }
        public Tm_Alert Tm_Alert___ { get; set; }
    }

    public static class Alert_Model
    {


        public static void GetDataRowCount(GridViewCustomBindingGetDataRowCountArgs e, int userId)
        {


            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(e.State);



            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }



            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tp_UserAlert Tp_UserAlert___ ")
                .Append("INNER JOIN Tm_Alert Tm_Alert___ ON Tp_UserAlert___.AlertId=Tm_Alert___.Id ")
                .Append("WHERE Tm_Alert___.IsActive='Y' AND Tp_UserAlert___.IsExistRecord='Y' AND Tp_UserAlert___.UserId =@0 ", userId)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);
            e.DataRowCount = dataRowCount;

        }

        public static void GetData(GridViewCustomBindingGetDataArgs e, int userId)
        {


            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(e.State);


            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(e.State);

            e.Data = GetDataList(userId, sqlCriteria, sqlSort, e.State.Pager.PageIndex, e.State.Pager.PageSize);

        }

        public static List<Alert_View__> GetDataList(int userId, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
        {



            if (sqlCriteria == null)
            {
                sqlCriteria = "";
            }
            if (sqlSort == null)
            {
                sqlSort = "";
            }

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }




            if (sqlSort == "")
            {
                sqlSort = "ORDER BY Tp_UserAlert___.LastShowTime DESC  ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tp_UserAlert___.*,Tm_Alert___.* ")
                .Append("FROM Tp_UserAlert Tp_UserAlert___ ")
                .Append("INNER JOIN Tm_Alert Tm_Alert___ ON Tp_UserAlert___.AlertId=Tm_Alert___.Id ")
                .Append("WHERE Tm_Alert___.IsActive='Y' AND Tp_UserAlert___.IsExistRecord='Y' AND Tp_UserAlert___.UserId =@0 ", userId)
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<Alert_View__> Alerts_;


            Alerts_ = DbProvider.dbApp.FetchManyToOne<Alert_View__, Tp_UserAlert, Tm_Alert>(m => m.GetHashCode(), ssql);

            if (Alerts_.Count == 0)
            {
                Alert_View__ item = new Alert_View__();
                Alerts_.Add(item);
            }



            return Alerts_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List User Alert";

            settings.KeyFieldName = "Tp_UserAlert___.Id";
            settings.Columns.Add("Tp_UserAlert___.Id").Visible = false;
            settings.Columns.Add("Tm_Alert___.Id").Visible = false;
            settings.Columns.Add("Tm_Alert___.AlertName");
            settings.Columns.Add("Tp_UserAlert___.LastShowTime");

            return settings;
        }

        public static string AjaxAlert(int userId)
        {

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>("SELECT T0.Id FROM Tp_UserAlert T0 WHERE T0.UserId=@0 AND IsShow='Y' ", userId);

            if ((Id.HasValue ? Id.Value : 0) == 0)
            {
                return "N";
            }
            else
            {
                return "Y";
            }

        }

        public static void AjaxAlertNonActive(int userId)
        {
            DbProvider.dbApp.Execute("UPDATE T0 SET T0.IsShow='N' FROM Tp_UserAlert T0 WHERE T0.UserId=@0", userId);  
        }




    }


}