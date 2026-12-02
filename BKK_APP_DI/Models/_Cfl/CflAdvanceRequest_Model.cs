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

using DevExpress.Web.ASPxEditors;

namespace Models._Cfl
{
    public class CflAdvanceRequest_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public Sql PocoSqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }


    public class CflAdvanceRequest_View__
    {
        public Tx_AdvanceRequest Tx_AdvanceRequest___ { get; set; }
        public Tm_User Tm_User___ { get; set; }
    
        
    }

    public class CflAdvanceRequest_Model
    { 

        public static void SetBindingData(GridViewModel state, int userId, CflAdvanceRequest_ParamModel cflParam)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "Tx_AdvanceRequest___");

            var dataRowCount = GetRowCount(userId, cflParam, sqlCriteria, formAuthorizeSqlWhere);
            var dataList = GetDataList(userId, cflParam, sqlCriteria, formAuthorizeSqlWhere, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflAdvanceRequest_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflAdvanceRequest_ParamModel cflParam, string sqlCriteria, Sql formAuthorizeSqlWhere)
        {

            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "Tx_AdvanceRequest___");
            }

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflParam.SqlWhere != "")
            {
                sqlCriteria = cflParam.SqlWhere + sqlCriteria;
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tx_AdvanceRequest Tx_AdvanceRequest___  ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_AdvanceRequest___.CreatedUser=Tm_User___.Id  ")
                .Append("WHERE 1=1 ")
                .Append(formAuthorizeSqlWhere)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflAdvanceRequest_View__> GetDataList(int userId, CflAdvanceRequest_ParamModel cflParam, string sqlCriteria, Sql formAuthorizeSqlWhere, string sqlSort, int PageIndex, int PageSize)
        {


            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequest", "Tx_AdvanceRequest___");
            }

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

            if (cflParam.SqlWhere != "")
            {
                sqlCriteria = cflParam.SqlWhere + sqlCriteria;
            }


            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }


            var sqlCriteria1 = PetaPoco.Sql.Builder
              .Append(formAuthorizeSqlWhere)
              .Append(sqlCriteria);

            var sqlSort1 = PetaPoco.Sql.Builder
              .Append(sqlSort);

            var CflAdvanceRequests_ = GetDataList(userId, sqlCriteria1, sqlSort1, PageIndex, PageSize);

            if (CflAdvanceRequests_.Count == 0)
            {
                CflAdvanceRequest_View__ item = new CflAdvanceRequest_View__();
                CflAdvanceRequests_.Add(item);
            }


            return CflAdvanceRequests_;

        }

        public static List<CflAdvanceRequest_View__> GetDataList(int userId, Sql sqlCriteria, Sql sqlSort, int PageIndex, int PageSize)
        {

            if (sqlCriteria == null)
            {
                sqlCriteria = PetaPoco.Sql.Builder
                .Append(" ");
            }

            if (sqlSort == null)
            {
                sqlSort = PetaPoco.Sql.Builder
                .Append(" ORDER BY (SELECT NULL) ");
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tx_AdvanceRequest___.*, Tm_User___.* ")
                .Append("FROM Tx_AdvanceRequest Tx_AdvanceRequest___  ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_AdvanceRequest___.CreatedUser=Tm_User___.Id  ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflAdvanceRequest_View__> CflAdvanceRequests_;


            CflAdvanceRequests_ = DbProvider.dbAppReadonly.FetchManyToOne<CflAdvanceRequest_View__, Tx_AdvanceRequest, Tm_User>(m => m.GetHashCode(), ssql);

            //if (CflAdvanceRequests_.Count == 0)
            //{
            //    CflAdvanceRequest_View__ item = new CflAdvanceRequest_View__();
            //    CflAdvanceRequests_.Add(item);
            //} 


            return CflAdvanceRequests_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflAdvanceRequest_ParamModel cflParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Advance Request";

            if (cflParam.Header != "")
            {
                settings.Name = "List Advance Request " + cflParam.Header;
            }

            settings.KeyFieldName = "Tx_AdvanceRequest___.Id";
            settings.Columns.Add("Tx_AdvanceRequest___.TransNo");
            settings.Columns.Add("Tx_AdvanceRequest___.TransDate");
            return settings;
        }


    }


}