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
    public class CflSellOutItem_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }


    public class CflSellOutItem_View__
    {
        public Tm_SellOutItem Tm_SellOutItem___ { get; set; }
        public Tm_SellOutItem_Detail Tm_SellOutItem_Detail___ { get; set; }
    }

    public class CflSellOutItem_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflSellOutItem_ParamModel cflParam)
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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflSellOutItem_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflSellOutItem_ParamModel cflSellOutItemParam, string sqlCriteria)
        {

            if (sqlCriteria != "" )
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflSellOutItemParam.SqlWhere != "" )
            {
                sqlCriteria = cflSellOutItemParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tm_SellOutItem Tm_SellOutItem___ ")
                .Append("INNER JOIN Tm_SellOutItem_Detail Tm_SellOutItem_Detail___ ON Tm_SellOutItem_Detail___.Id=Tm_SellOutItem___.Id ")
                .Append(" WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflSellOutItem_View__> GetDataList(int userId, CflSellOutItem_ParamModel cflSellOutItemParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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

            if (cflSellOutItemParam.SqlWhere != "")
            {
                sqlCriteria = cflSellOutItemParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tm_SellOutItem___.*, Tm_SellOutItem_Detail___.* ")
                .Append("FROM Tm_SellOutItem Tm_SellOutItem___ ")
                .Append("INNER JOIN Tm_SellOutItem_Detail Tm_SellOutItem_Detail___ ON Tm_SellOutItem_Detail___.Id=Tm_SellOutItem___.Id ")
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


            List<CflSellOutItem_View__> CflSellOutItems_;


            CflSellOutItems_ = DbProvider.dbAppReadonly.FetchManyToOne<CflSellOutItem_View__, Tm_SellOutItem, Tm_SellOutItem_Detail>(m => m.GetHashCode(), ssql);

            if (CflSellOutItems_.Count == 0)
            {
                CflSellOutItem_View__ item = new CflSellOutItem_View__();
                CflSellOutItems_.Add(item);
            }

            return CflSellOutItems_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();


            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflSellOutItem_ParamModel cflSellOutItemParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Sell Out Item";

            if (cflSellOutItemParam.Header != "" )
            {
                settings.Name = "List Sell Out Item " + cflSellOutItemParam.Header;
            }

            settings.KeyFieldName = "Tm_SellOutItem_Detail___.DetId";
            settings.Columns.Add("Tm_SellOutItem_Detail___.ItemCodeDist");
            settings.Columns.Add("Tm_SellOutItem_Detail___.ItemNameDist");
            return settings;
        }


    }


}