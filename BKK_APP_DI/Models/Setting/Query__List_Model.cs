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

namespace Models.Setting.Query
{

    public class Tm_Query_View__
    {
        public Tm_Query Tm_Query___ { get; set; }
        public Tm_QueryGroup Tm_QueryGroup___ { get; set; }
    }

    public class Query__List_Model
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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_Query_View__> dataList)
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
                .Append("FROM Tm_Query Tm_Query___  ")
                .Append("LEFT JOIN Tm_QueryGroup Tm_QueryGroup___   ON Tm_Query___.GroupId=Tm_QueryGroup___.Id ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<Tm_Query_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT Tm_Query___.*, Tm_QueryGroup___.* ")
                .Append("FROM Tm_Query Tm_Query___  ")
                .Append("LEFT JOIN Tm_QueryGroup Tm_QueryGroup___   ON Tm_Query___.GroupId=Tm_QueryGroup___.Id ")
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


            List<Tm_Query_View__> tm_Items;


            tm_Items = DbProvider.dbAppReadonly.FetchManyToOne<Tm_Query_View__, Tm_Query, Tm_QueryGroup>(m => m.GetHashCode(), ssql);

            if (tm_Items.Count == 0)
            {
                Tm_Query_View__ tm_Item = new Tm_Query_View__();
                tm_Items.Add(tm_Item);
            }


            return tm_Items;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            //viewModel.KeyFieldName = "Tm_Query___.Id";
            //viewModel.Columns.Add("Tm_Query___.Id");
            //viewModel.Columns.Add("Tm_Query___.QueryName"); 
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Query";
            settings.KeyFieldName = "Tm_Query___.Id";
            settings.Columns.Add("Tm_Query___.Id", "Id");
            settings.Columns.Add("Tm_Query___.QueryName", "Query Name"); 

            return settings;
        }

    }


}