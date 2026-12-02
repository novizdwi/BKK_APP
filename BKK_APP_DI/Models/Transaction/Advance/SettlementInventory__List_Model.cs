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

namespace Models.Transaction.SettlementInventory
{
    public class ListFindParam
    {
        public bool IsFindTransDate { get; set; }
        public DateTime? TransDate_From { get; set; }
        public DateTime? TransDate_To { get; set; }
    }

 

    public class Tx_SettlementInventory_View__
    {
        public Tx_SettlementInventory Tx_SettlementInventory___ { get; set; }
        public Ts_List Ts_List___Status { get; set; }
        public Tm_User Tm_User___ { get; set; } 
    }

    public class SettlementInventory__List_Model
    {

      

        public static void SetBindingData(GridViewModel state, int userId, ListFindParam param)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);
            var formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "Tx_SettlementInventory___");

            var dataRowCount = GetRowCount(userId, param, sqlCriteria, formAuthorizeSqlWhere);
            var dataList = GetDataList(userId, param, sqlCriteria, formAuthorizeSqlWhere, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tx_SettlementInventory_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(int userId, ListFindParam param, string sqlCriteria, Sql formAuthorizeSqlWhere)
        {
            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "Tx_SettlementInventory___");
            }

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            Sql ssqlIsFindTransDate = new Sql();
            if (param != null)
            {
                if (param.IsFindTransDate)
                {
                    if (param.TransDate_From != null)
                    {
                        ssqlIsFindTransDate = ssqlIsFindTransDate.Append(" AND Tx_SettlementInventory___.TransDate>=@0", param.TransDate_From.Value.Date);
                    }
                    if (param.TransDate_To != null)
                    {
                        ssqlIsFindTransDate = ssqlIsFindTransDate.Append(" AND Tx_SettlementInventory___.TransDate<=@0", param.TransDate_To.Value.Date);
                    }

                }
            }


            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tx_SettlementInventory Tx_SettlementInventory___   ")
                .Append("LEFT JOIN Ts_List Ts_List___Status   ON Ts_List___Status.[Type]='SettlementInventory_Status' AND Tx_SettlementInventory___.Status=Ts_List___Status.Code ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_SettlementInventory___.CreatedUser=Tm_User___.Id  ") 
                .Append("WHERE Tx_SettlementInventory___.TransType='SettlementInventory'  ")
                .Append(ssqlIsFindTransDate)
                .Append(formAuthorizeSqlWhere)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static List<Tx_SettlementInventory_View__> GetDataList(int userId, ListFindParam param, string sqlCriteria, Sql formAuthorizeSqlWhere, string sqlSort, int PageIndex, int PageSize)
        {
            if (formAuthorizeSqlWhere == null)
            {
                formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(userId, "SettlementInventory", "Tx_SettlementInventory___");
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


            if (sqlSort == "")
            {
                sqlSort = " ORDER BY Tx_SettlementInventory___.TransNo DESC";
            }

            Sql ssqlIsFindTransDate = new Sql();
            if (param != null)
            {
                if (param.IsFindTransDate)
                {
                    if (param.TransDate_From != null)
                    {
                        ssqlIsFindTransDate = ssqlIsFindTransDate.Append(" AND Tx_SettlementInventory___.TransDate>=@0", param.TransDate_From.Value.Date);
                    }
                    if (param.TransDate_To != null)
                    {
                        ssqlIsFindTransDate = ssqlIsFindTransDate.Append(" AND Tx_SettlementInventory___.TransDate<=@0", param.TransDate_To.Value.Date);
                    }

                }
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tx_SettlementInventory___.*,Ts_List___Status.*, Tm_User___.*  ")
                .Append("FROM Tx_SettlementInventory Tx_SettlementInventory___   ")
                .Append("LEFT JOIN Ts_List Ts_List___Status   ON Ts_List___Status.[Type]='SettlementInventory_Status' AND Tx_SettlementInventory___.Status=Ts_List___Status.Code ")
                .Append("LEFT JOIN Tm_User Tm_User___   ON Tx_SettlementInventory___.CreatedUser=Tm_User___.Id  ") 
                .Append("WHERE Tx_SettlementInventory___.TransType='SettlementInventory'  ")
                .Append(ssqlIsFindTransDate)
                .Append(formAuthorizeSqlWhere)
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append("OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<Tx_SettlementInventory_View__> tx_SettlementInventorys;


            tx_SettlementInventorys = DbProvider.dbAppReadonly.FetchManyToOne<Tx_SettlementInventory_View__, Tx_SettlementInventory, Ts_List, Tm_User>(m => m.GetHashCode(), ssql);

            if (tx_SettlementInventorys.Count == 0)
            {
                Tx_SettlementInventory_View__ tx_SettlementInventory = new Tx_SettlementInventory_View__();
                tx_SettlementInventorys.Add(tx_SettlementInventory);
            }



            return tx_SettlementInventorys;

        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Settlement Inventory";

            settings.KeyFieldName = "Tx_SettlementInventory___.Id";
            settings.Columns.Add("Tx_SettlementInventory___.Id").Visible = false;
            settings.Columns.Add("Tx_SettlementInventory___.TransNo", "Trans No.");
            settings.Columns.Add("Tx_SettlementInventory___.TransDate", "Trans Date", MVCxGridViewColumnType.DateEdit).PropertiesEdit.DisplayFormatString = "dd/MM/yyyy";
            
            settings.Columns.Add("Ts_List___Status.Name", "Status"); 
            return settings;
        }

    }


}