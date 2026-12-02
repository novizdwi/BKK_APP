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
    public class CflCoa_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflCoaModel_
    {
        public string ActId { get; set; }
        public string AcctCode { get; set; }
        public string AcctName { get; set; }
        public string ActCurr { get; set; }
        public string CfwRlvnt { get; set; }
    }

    public class CflOADMDefaultModel_
    {
        public string CfwInDflt { get; set; }
        public string CfwOutDflt { get; set; }
    }

    public class CflCoa_View__
    {
        public CflCoaModel_ OACT___ { get; set; }

        public CflOADMDefaultModel_ OADM___ { get; set; }
    }

    public class CflCoa_Model
    {

        public static void SetBindingData(GridViewModel state, int userId, CflCoa_ParamModel cflCoaParam )
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(userId, cflCoaParam, sqlCriteria);
            var dataList = GetDataList(userId, cflCoaParam, sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflCoa_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflCoa_ParamModel cflCoaParam, string sqlCriteria)
        { 

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflCoaParam.SqlWhere != "")
            {
                sqlCriteria = cflCoaParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OACT OACT___  (NOLOCK)  ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.OADM OADM___  (NOLOCK) ON 1=1  ")
                .Append("WHERE OACT___.Postable='Y' ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static List<CflCoa_View__> GetDataList(int userId, CflCoa_ParamModel cflCoaParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
        {


            
            if (sqlSort == null)
            {
                sqlSort = "";
            }

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            if (cflCoaParam.SqlWhere != "")
            {
                sqlCriteria = cflCoaParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OACT___.ActId, OACT___.AcctCode, OACT___.AcctName, OACT___.ActCurr, OACT___.CfwRlvnt, OADM___.CfwInDflt, OADM___.CfwOutDflt ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OACT OACT___  (NOLOCK)  ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.OADM OADM___  (NOLOCK) ON 1=1  ")
                .Append("WHERE OACT___.Postable='Y' ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflCoa_View__> CflCoas_;


            CflCoas_ = DbProvider.dbAppReadonly.FetchManyToOne<CflCoa_View__, CflCoaModel_, CflOADMDefaultModel_>(m => m.GetHashCode(), ssql);

            if (CflCoas_.Count == 0)
            {
                CflCoa_View__ item = new CflCoa_View__();
                CflCoas_.Add(item);
            }

            return CflCoas_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflCoa_ParamModel cflCoaParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List COA";

            if (cflCoaParam.Header != "")
            {
                settings.Name = "List COA " + cflCoaParam.Header;
            }
            settings.KeyFieldName = "OACT___.ActId";
            settings.Columns.Add("OACT___.ActId", "COA Code");
            settings.Columns.Add("OACT___.AcctCode").Visible = false;
            settings.Columns.Add("OACT___.AcctName", "COA Name");

            return settings;
        }


    }


}