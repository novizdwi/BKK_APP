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

namespace Models.Master.SellOutItem
{
     

    public class Tm_SellOutItem_View__
    {
        public Tm_SellOutItem Tm_SellOutItem___ { get; set; } 
    }

    public class SellOutItem__List_Model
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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_SellOutItem_View__> dataList)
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
                .Append("FROM Tm_SellOutItem Tm_SellOutItem___  ") 
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);
            return dataRowCount;
        }


        public static List<Tm_SellOutItem_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT Tm_SellOutItem___.*  ")
                .Append("FROM Tm_SellOutItem Tm_SellOutItem___  ") 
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


            List<Tm_SellOutItem_View__> tm_SellOutItems;


            tm_SellOutItems = DbProvider.dbApp.FetchManyToOne<Tm_SellOutItem_View__, Tm_SellOutItem >(m => m.GetHashCode(), ssql);

            if (tm_SellOutItems.Count == 0)
            {
                Tm_SellOutItem_View__ tx_View = new Tm_SellOutItem_View__();
                tm_SellOutItems.Add(tx_View);
            }



            return tm_SellOutItems;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();
             
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Sell Out Item ";

            settings.KeyFieldName = "Tm_SellOutItem___.Id";
            settings.Columns.Add("Tm_SellOutItem___.Id").Visible = false; 
            settings.Columns.Add("Tm_SellOutItem___.BpCode");

            return settings;
        }

    }


}