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

namespace Models.Setting.Approval
{

    public class Tm_Approval_View__
    {
        public Tm_Approval Tm_Approval___ { get; set; }
        public Ts_LayoutForm Ts_LayoutForm___ { get; set; }
    }

    public class Approval__List_Model
    {

        

        public static void SetBindingData(GridViewModel state)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(sqlCriteria);
            var dataList = GetDataList(sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

            state.ProcessCustomBinding(
               new GridViewCustomBindingGetDataRowCountHandler(args =>
               {
                   GetDataRowCount(args, dataRowCount);
               }),
               new GridViewCustomBindingGetDataHandler(args =>
               {
                   GetData(args, dataList);
               })
           );

        }

        public static void GetDataRowCount(GridViewCustomBindingGetDataRowCountArgs e, int dataRowCount)
        {

            e.DataRowCount = dataRowCount;

        }


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_Approval_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(string sqlCriteria)
        {



            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tm_Approval Tm_Approval___  ")
                .Append("LEFT JOIN Ts_LayoutForm Ts_LayoutForm___  ON Tm_Approval___.FormCode=Ts_LayoutForm___.LayoutFormCode ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static List<Tm_Approval_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tm_Approval___.*, Ts_LayoutForm___.* ")
                .Append("FROM Tm_Approval Tm_Approval___  ")
                .Append("LEFT JOIN Ts_LayoutForm Ts_LayoutForm___  ON Tm_Approval___.FormCode=Ts_LayoutForm___.LayoutFormCode ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append("OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<Tm_Approval_View__> tm_Items;


            tm_Items = DbProvider.dbAppReadonly.FetchManyToOne<Tm_Approval_View__, Tm_Approval, Ts_LayoutForm>(m => m.GetHashCode(), ssql);

            if (tm_Items.Count == 0)
            {
                Tm_Approval_View__ tm_Item = new Tm_Approval_View__();
                tm_Items.Add(tm_Item);
            }


            return tm_Items;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            //viewModel.KeyFieldName = "Tm_Approval___.Id";
            //viewModel.Columns.Add("Tm_Approval___.Id");
            //viewModel.Columns.Add("Tm_Approval___.ApprovalName"); 
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Approval";
            settings.KeyFieldName = "Tm_Approval___.Id";
            settings.Columns.Add("Tm_Approval___.Id", "Id");
            settings.Columns.Add("Tm_Approval___.ApprovalName", "Approval Name"); 

            return settings;
        }

    }


}