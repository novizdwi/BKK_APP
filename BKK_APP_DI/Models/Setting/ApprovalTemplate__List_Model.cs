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

namespace Models.Setting.ApprovalTemplate
{

    public class Tm_ApprovalTemplate_View__
    {
        public Tm_ApprovalTemplate Tm_ApprovalTemplate___ { get; set; }
    }

    public class ApprovalTemplate__List_Model
    {



        public void SetBindingData(GridViewModel state)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(sqlCriteria);
            var pageIndexSearch = (Math.Ceiling((decimal)dataRowCount / (decimal)state.Pager.PageSize)) - 1;
            if (pageIndexSearch < 0)
            {
                pageIndexSearch = 0;
            }
            int pageIndexCurrent = state.Pager.PageIndex;
            if (pageIndexSearch < pageIndexCurrent)
            {
                pageIndexCurrent = (int)pageIndexSearch;
            }
            var dataList = GetDataList(sqlCriteria, sqlSort, pageIndexCurrent, state.Pager.PageSize);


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

        public void GetDataRowCount(GridViewCustomBindingGetDataRowCountArgs e, int dataRowCount)
        {

            e.DataRowCount = dataRowCount;

        }


        public void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_ApprovalTemplate_View__> dataList)
        {

            e.Data = dataList;

        }

        public int GetRowCount(string sqlCriteria)
        {



            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tm_ApprovalTemplate Tm_ApprovalTemplate___  ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public List<Tm_ApprovalTemplate_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT Tm_ApprovalTemplate___.* ")
                .Append("FROM Tm_ApprovalTemplate Tm_ApprovalTemplate___  ")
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


            List<Tm_ApprovalTemplate_View__> tm_Items;


            tm_Items = DbProvider.dbAppReadonly.FetchManyToOne<Tm_ApprovalTemplate_View__, Tm_ApprovalTemplate>(m => m.GetHashCode(), ssql);

            if (tm_Items.Count == 0)
            {
                Tm_ApprovalTemplate_View__ tm_Item = new Tm_ApprovalTemplate_View__();
                tm_Items.Add(tm_Item);
            }


            return tm_Items;

        }


        public GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            //viewModel.KeyFieldName = "Tm_ApprovalTemplate___.Id";
            //viewModel.Columns.Add("Tm_ApprovalTemplate___.Id");
            //viewModel.Columns.Add("Tm_ApprovalTemplate___.GroupName"); 
            return viewModel;
        }


        public GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List ApprovalTemplate";
            settings.KeyFieldName = "Tm_ApprovalTemplate___.Id";
            settings.Columns.Add("Tm_ApprovalTemplate___.Id", "Id");
            settings.Columns.Add("Tm_ApprovalTemplate___.TemplateName", "Template Name");

            return settings;
        }

    }


}