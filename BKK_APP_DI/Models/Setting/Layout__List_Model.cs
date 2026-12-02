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

namespace Models.Setting.Layout
{
    //di buat karena supaya tidak tidak ikut query ke type image : sehingga nanti prosesnya menjadi ringan
    public class Tm_Layout_
    {
        public int Id { get; set; }
        public string LayoutFormCode { get; set; }
        public string LayoutName { get; set; }
        public string Description { get; set; }
        public Guid Uid { get; set; }
        public string IsActive { get; set; }
    }

    public class Tm_Layout_View__
    {
        public Tm_Layout_ Tm_Layout___ { get; set; }
        public Ts_LayoutForm Ts_LayoutForm___ { get; set; }
    }

    public class Layout__List_Model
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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_Layout_View__> dataList)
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
                .Append("SELECT COUNT(Tm_Layout___.Id) AS IDU ")
                .Append("FROM Tm_Layout Tm_Layout___  ")
                .Append("LEFT JOIN Ts_LayoutForm Ts_LayoutForm___  ON Tm_Layout___.LayoutFormCode=Ts_LayoutForm___.LayoutFormCode ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<Tm_Layout_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT Tm_Layout___.Id,Tm_Layout___.LayoutFormCode,Tm_Layout___.LayoutName, Tm_Layout___.Description,Tm_Layout___.Uid, Tm_Layout___.IsActive, Ts_LayoutForm___.* ")
                .Append("FROM Tm_Layout Tm_Layout___  ")
                .Append("LEFT JOIN Ts_LayoutForm Ts_LayoutForm___  ON Tm_Layout___.LayoutFormCode=Ts_LayoutForm___.LayoutFormCode ")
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



            List<Tm_Layout_View__> tm_Items;


            tm_Items = DbProvider.dbAppReadonly.FetchManyToOne<Tm_Layout_View__, Tm_Layout_, Ts_LayoutForm>(m => m.GetHashCode(), ssql);

            if (tm_Items.Count == 0)
            {
                Tm_Layout_View__ tm_Item = new Tm_Layout_View__();
                tm_Items.Add(tm_Item);
            }


            return tm_Items;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

    
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Layout";
            settings.KeyFieldName = "Tm_Layout___.Id";
            settings.Columns.Add("Tm_Layout___.Id", "Id").Visible = false;
            settings.Columns.Add("Ts_LayoutForm___.LayoutFormName", "Layout Form Name");
            settings.Columns.Add("Tm_Layout___.LayoutName", "Layout Name");


            return settings;
        }

    }


}