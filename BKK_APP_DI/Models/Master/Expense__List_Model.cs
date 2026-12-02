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

namespace Models.Master.Expense
{
     

    public class Tm_Expense_View__
    {
        public Tm_Expense Tm_Expense___ { get; set; } 
    }

    public class Expense__List_Model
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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_Expense_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(string sqlCriteria)
        {




            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tm_Expense Tm_Expense___  ") 
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);
            return dataRowCount;
        }


        public static List<Tm_Expense_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                sqlSort = "ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tm_Expense___.*  ")
                .Append("FROM Tm_Expense Tm_Expense___  ") 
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


            List<Tm_Expense_View__> tm_Expenses;


            tm_Expenses = DbProvider.dbApp.FetchManyToOne<Tm_Expense_View__, Tm_Expense >(m => m.GetHashCode(), ssql);

            if (tm_Expenses.Count == 0)
            {
                Tm_Expense_View__ tx_View = new Tm_Expense_View__();
                tm_Expenses.Add(tx_View);
            }



            return tm_Expenses;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();
             
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Expense ";

            settings.KeyFieldName = "Tm_Expense___.Id";
            settings.Columns.Add("Tm_Expense___.Id").Visible = false; 
            settings.Columns.Add("Tm_Expense___.CoaCode");

            return settings;
        }

    }


}