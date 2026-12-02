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
    public class CflWhs_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflWhsModel_
    {
        public string WhsCode { get; set; }
        public string WhsName { get; set; }
    }

    public class CflWhs_View__
    {
        public CflWhsModel_ OWHS___ { get; set; }
    }

    public class CflWhs_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflWhs_ParamModel cflParam)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(userId, cflParam, sqlCriteria);
            var dataList = GetDataList(userId, cflParam, sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflWhs_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflWhs_ParamModel cflWhsParam, string sqlCriteria)
        {

            if (sqlCriteria != "" )
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflWhsParam.SqlWhere != "" )
            {
                sqlCriteria = cflWhsParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OWHS OWHS___ (NOLOCK)  ")
                .Append(" WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflWhs_View__> GetDataList(int userId, CflWhs_ParamModel cflWhsParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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

            if (cflWhsParam.SqlWhere != "")
            {
                sqlCriteria = cflWhsParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OWHS___.WhsCode, OWHS___.WhsName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OWHS OWHS___ (NOLOCK) ")
                .Append(" WHERE 1=1 ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflWhs_View__> CflWhss_;


            CflWhss_ = DbProvider.dbAppReadonly.FetchManyToOne<CflWhs_View__, CflWhsModel_>(m => m.GetHashCode(), ssql);

            if (CflWhss_.Count == 0)
            {
                CflWhs_View__ item = new CflWhs_View__();
                CflWhss_.Add(item);
            }

            return CflWhss_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();


            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflWhs_ParamModel cflWhsParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Warehouse";

            if (cflWhsParam.Header != "" )
            {
                settings.Name = "List Warehouse " + cflWhsParam.Header;
            }

            settings.KeyFieldName = "OWHS___.WhsCode";
            settings.Columns.Add("OWHS___.WhsName");
            return settings;
        }


    }


}