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
    public class CflItem_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflItemModel_
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string SalUnitMsr { get; set; }
    }

    public class CflItemGrpModel_
    {
        public int ItmsGrpCod { get; set; }
        public string ItmsGrpNam { get; set; }
    }

    public class CflItemPriceListModel_
    {
        public decimal Price { get; set; }
    }

    public class CflItem_View__
    {
        public CflItemModel_ OITM___ { get; set; }
        public CflItemGrpModel_ OITB___ { get; set; }
        public CflItemPriceListModel_ ITM1___ { get; set; }
    }

    public class CflItem_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflItem_ParamModel cflParam)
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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflItem_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflItem_ParamModel cflItemParam, string sqlCriteria)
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
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.OITB OITB___ (NOLOCK) ON OITB___.ItmsGrpCod =  OITM___.ItmsGrpCod ")
                .Append(" INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.ITM1 ITM1___ ON ITM1___.ItemCode = OITM___.ItemCode")
                .Append(" WHERE 1=1 AND ISNULL(OITM___.U_IDU_WebActive,'N') = 'Y' AND ITM1___.PriceList = 12 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflItem_View__> GetDataList(int userId, CflItem_ParamModel cflItemParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT OITM___.ItemCode, OITM___.ItemName, OITM___.SalUnitMsr ,OITB___.ItmsGrpNam, ITM1___.Price ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OITM OITM___ (NOLOCK) ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.OITB OITB___ (NOLOCK) ON OITB___.ItmsGrpCod =  OITM___.ItmsGrpCod ")
                .Append(" INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.ITM1 ITM1___ ON ITM1___.ItemCode = OITM___.ItemCode")
                .Append(" WHERE 1=1 AND ISNULL(OITM___.U_IDU_WebActive,'N') = 'Y' AND ITM1___.PriceList = 12 ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflItem_View__> CflItems_;


            CflItems_ = DbProvider.dbAppReadonly.FetchManyToOne<CflItem_View__, CflItemModel_, CflItemGrpModel_, CflItemPriceListModel_>(m => m.GetHashCode(), ssql);

            if (CflItems_.Count == 0)
            {
                CflItem_View__ item = new CflItem_View__();
                CflItems_.Add(item);
            }

            return CflItems_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();


            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflItem_ParamModel cflItemParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Item";

            if (cflItemParam.Header != "" )
            {
                settings.Name = "List Item " + cflItemParam.Header;
            }

            settings.KeyFieldName = "OITM___.ItemCode";
            settings.Columns.Add("OITM___.ItemCode");
            settings.Columns.Add("OITM___.ItemName");
            settings.Columns.Add("ITM1___.Price");
            return settings;
        }


    }


}