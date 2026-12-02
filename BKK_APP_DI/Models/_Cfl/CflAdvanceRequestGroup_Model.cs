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
    public class CflAdvanceRequestGroup_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public Sql PocoSqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }


    public class CflAdvanceRequestGroup_View__
    {
        public Tx_AdvanceRequestGroup Tx_AdvanceRequestGroup___ { get; set; }
        public Tm_User Tm_User___ { get; set; } 
    }

    public class CflAdvanceRequestGroup_Model
    { 

        public static void SetBindingData(GridViewModel state, int userId, CflAdvanceRequestGroup_ParamModel cflParam)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "Tx_AdvanceRequestGroup___");

            var dataRowCount = GetRowCount(userId, cflParam, sqlCriteria, formAuthorizeSqlWhere);
            var dataList = GetDataList(userId, cflParam, sqlCriteria,formAuthorizeSqlWhere, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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

        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflAdvanceRequestGroup_View__> dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflAdvanceRequestGroup_ParamModel cflParam, string sqlCriteria, Sql formAuthorizeSqlWhere)
        {
            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "Tx_AdvanceRequestGroup___");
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
                .Append("FROM Tx_AdvanceRequestGroup Tx_AdvanceRequestGroup___  ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_AdvanceRequestGroup___.CreatedUser=Tm_User___.Id  ")
                .Append("WHERE 1=1 ")
                .Append(formAuthorizeSqlWhere)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflAdvanceRequestGroup_View__> GetDataList(int userId, CflAdvanceRequestGroup_ParamModel cflParam, string sqlCriteria, Sql formAuthorizeSqlWhere, string sqlSort, int PageIndex, int PageSize)
        {


            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "AdvanceRequestGroup", "Tx_AdvanceRequestGroup___");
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

            var CflAdvanceRequestGroups_ = GetDataList(userId, sqlCriteria1, sqlSort1, PageIndex, PageSize);

            if (CflAdvanceRequestGroups_.Count == 0)
            {
                CflAdvanceRequestGroup_View__ item = new CflAdvanceRequestGroup_View__();
                CflAdvanceRequestGroups_.Add(item);
            }


            return CflAdvanceRequestGroups_;

        }

        public static List<CflAdvanceRequestGroup_View__> GetDataList(int userId, Sql sqlCriteria, Sql sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT Tx_AdvanceRequestGroup___.* , Tm_User___.*  ")
                .Append("FROM Tx_AdvanceRequestGroup Tx_AdvanceRequestGroup___  ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_AdvanceRequestGroup___.CreatedUser=Tm_User___.Id  ")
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


            List<CflAdvanceRequestGroup_View__> CflAdvanceRequestGroups_;


            CflAdvanceRequestGroups_ = DbProvider.dbAppReadonly.FetchManyToOne<CflAdvanceRequestGroup_View__, Tx_AdvanceRequestGroup, Tm_User >(m => m.GetHashCode(), ssql);

            //if (CflAdvanceRequestGroups_.Count == 0)
            //{
            //    CflAdvanceRequestGroup_View__ item = new CflAdvanceRequestGroup_View__();
            //    CflAdvanceRequestGroups_.Add(item);
            //} 


            return CflAdvanceRequestGroups_;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(CflAdvanceRequestGroup_ParamModel cflParam)
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Request Group";

            if (cflParam.Header != "")
            {
                settings.Name = "List Request Group " + cflParam.Header;
            }

            settings.KeyFieldName = "Tx_AdvanceRequestGroup___.Id";
            settings.Columns.Add("Tx_AdvanceRequestGroup___.TransNo");
            settings.Columns.Add("Tx_AdvanceRequestGroup___.TransDate"); 
            return settings;
        }


    }


}