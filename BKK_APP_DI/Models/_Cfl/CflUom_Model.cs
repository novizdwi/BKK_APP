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
    public class CflUom_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflUomModel_
    {
        public int UomEntry { get; set; }
        public string UomCode { get; set; }
        public string UomName { get; set; }
    }

    public class CflUomGrpModel_
    {
        public int UomEntry { get; set; }
        public int UgpEntry { get; set; }
        public decimal BaseQty { get; set; }
    }

    public class CflUom_View__
    {
        public CflUomModel_ OUOM___ { get; set; }
        public CflUomGrpModel_ UGP1___ { get; set; }
    }

    public class CflUom_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflUom_ParamModel cflParam)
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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflUom_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflUom_ParamModel cflItemParam, string sqlCriteria)
        {

            if (sqlCriteria != "" )
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflItemParam.SqlWhere != "" )
            {
                sqlCriteria = cflItemParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OITM OITM___ (NOLOCK)  ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.UGP1 UGP1___ (NOLOCK) ON UGP1___.UgpEntry =  OITM___.UgpEntry AND UGP1___.IsActive='Y' ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.OUOM OUOM___ (NOLOCK) ON UGP1___.UomEntry =  OUOM___.UomEntry ")
                .Append(" WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflUom_View__> GetDataList(int userId, CflUom_ParamModel cflItemParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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

            if (cflItemParam.SqlWhere != "")
            {
                sqlCriteria = cflItemParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OUOM___.UomEntry, OUOM___.UomCode, OUOM___.UomName ,UGP1___.BaseQty ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OITM OITM___ (NOLOCK)  ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.UGP1 UGP1___ (NOLOCK) ON UGP1___.UgpEntry =  OITM___.UgpEntry AND UGP1___.IsActive='Y' ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.OUOM OUOM___ (NOLOCK) ON UGP1___.UomEntry =  OUOM___.UomEntry ")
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


            List<CflUom_View__> CflUoms_;


            CflUoms_ = DbProvider.dbAppReadonly.FetchManyToOne<CflUom_View__, CflUomModel_, CflUomGrpModel_>(m => m.GetHashCode(), ssql);

            if (CflUoms_.Count == 0)
            {
                CflUom_View__ item = new CflUom_View__();
                CflUoms_.Add(item);
            }

            return CflUoms_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();


            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflUom_ParamModel cflItemParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Item";

            if (cflItemParam.Header != "" )
            {
                settings.Name = "List Uom " + cflItemParam.Header;
            }

            settings.KeyFieldName = "OUOM___.UomEntry";
            settings.Columns.Add("OUOM___.UomCode");
            settings.Columns.Add("OUOM___.UomName");
            settings.Columns.Add("UGP1___.BaseQty");
            return settings;
        }


    }


}