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
    public class CflBatchNumber_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }

    public class CflBatchNumberModel_
    {
        public string AbsEntry { get; set; }
        public string DistNumber { get; set; }
        public string ItemCode { get; set; }
    }

    public class CflBatchWhsModel_
    {
        public string AbsEntry { get; set; }
        public string WhsCode { get; set; }
        public long Quantity { get; set; }
    }

    public class CflBatchNumber_View__
    {
        public CflBatchNumberModel_ OBTN___ { get; set; }
        public CflBatchWhsModel_ OBTQ___ { get; set; }
    }

    public class CflBatchNumber_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflBatchNumber_ParamModel cflParam)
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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflBatchNumber_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflBatchNumber_ParamModel cflBatchNumberParam, string sqlCriteria)
        {

            if (sqlCriteria != "" )
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflBatchNumberParam.SqlWhere != "" )
            {
                sqlCriteria = cflBatchNumberParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OBTN OBTN___ (NOLOCK)  ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.OBTQ OBTQ___ (NOLOCK) ")
                .Append("ON  OBTN___.ItemCode=OBTQ___.ItemCode AND  OBTN___.SysNumber=OBTQ___.SysNumber AND OBTQ___.Quantity>0  ")
                .Append(" WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflBatchNumber_View__> GetDataList(int userId, CflBatchNumber_ParamModel cflBatchNumberParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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

            if (cflBatchNumberParam.SqlWhere != "")
            {
                sqlCriteria = cflBatchNumberParam.SqlWhere + sqlCriteria;
            }



            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OBTN___.AbsEntry, OBTN___.DistNumber, OBTN___.ItemCode, OBTQ___.WhsCode, OBTQ___.Quantity ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OBTN OBTN___ (NOLOCK)  ")
                .Append("INNER JOIN [" + DbProvider.dbSap_Name + "].DBO.OBTQ OBTQ___ (NOLOCK) ")
                .Append("ON  OBTN___.ItemCode=OBTQ___.ItemCode AND  OBTN___.SysNumber=OBTQ___.SysNumber AND OBTQ___.Quantity>0  ")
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


            List<CflBatchNumber_View__> CflBatchNumbers_;


            CflBatchNumbers_ = DbProvider.dbAppReadonly.FetchManyToOne<CflBatchNumber_View__, CflBatchNumberModel_, CflBatchWhsModel_>(m => m.GetHashCode(), ssql);

            if (CflBatchNumbers_.Count == 0)
            {
                CflBatchNumber_View__ item = new CflBatchNumber_View__();
                CflBatchNumbers_.Add(item);
            }

            return CflBatchNumbers_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();


            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflBatchNumber_ParamModel cflBatchNumberParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Batch Numbers";

            if (cflBatchNumberParam.Header != "" )
            {
                settings.Name = "List Batch Numbers " + cflBatchNumberParam.Header;
            }

            settings.KeyFieldName = "OBTN___.AbsEntry";
            settings.Columns.Add("OBTN___.ItemCode");
            settings.Columns.Add("OBTN___.DistNumber");
            settings.Columns.Add("OBTQ___.WhsCode");
            settings.Columns.Add("OBTQ___.Quantity");
            return settings;
        }


    }


}