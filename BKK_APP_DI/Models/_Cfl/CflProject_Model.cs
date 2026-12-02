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

using Models._Utils;
using Models._PetaPoco;

namespace Models._Cfl
{
    public class CflProject_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflProjectModel_
    {
        public string PrjCode { get; set; }
        public string PrjName { get; set; } 
    }
    public class CflProject_View__
    {
        public CflProjectModel_ OPRJ___ { get; set; }
    }

    public class CflProject_Model
    {

        public static void SetBindingData(GridViewModel state, int userId, CflProject_ParamModel cflProjectParam )
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(userId, cflProjectParam, sqlCriteria);
            var dataList = GetDataList(userId, cflProjectParam, sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflProject_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflProject_ParamModel cflProjectParam, string sqlCriteria)
        { 

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflProjectParam.SqlWhere != "")
            {
                sqlCriteria = cflProjectParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OPRJ OPRJ___  (NOLOCK)  ")
                .Append("WHERE OPRJ___.Active='Y' ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static List<CflProject_View__> GetDataList(int userId, CflProject_ParamModel cflProjectParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
        {


            
            if (sqlSort == null)
            {
                sqlSort = "";
            }

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            if (cflProjectParam.SqlWhere != "")
            {
                sqlCriteria = cflProjectParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OPRJ___.PrjCode, OPRJ___.PrjName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OPRJ OPRJ___  (NOLOCK)  ")
                .Append("WHERE OPRJ___.Active='Y' ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflProject_View__> CflProjects_;


            CflProjects_ = DbProvider.dbAppReadonly.FetchManyToOne<CflProject_View__, CflProjectModel_>(m => m.GetHashCode(), ssql);

            if (CflProjects_.Count == 0)
            {
                CflProject_View__ item = new CflProject_View__();
                CflProjects_.Add(item);
            }

            return CflProjects_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflProject_ParamModel cflProjectParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Project";

            if (cflProjectParam.Header != "")
            {
                settings.Name = "List Project " + cflProjectParam.Header;
            }
            settings.KeyFieldName = "OPRJ___.PrjCode";
            settings.Columns.Add("OPRJ___.PrjCode", "PrjCode"); 

            return settings;
        }


    }


}