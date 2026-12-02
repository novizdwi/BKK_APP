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

namespace Models.Authentication.Role
{
    public class Tm_Role_View__
    {
        public Tm_Role Tm_Role___ { get; set; }
    }

    public static class Role__List_Model 
    {

        //public static void SetBindingData(GridViewModel state )
        //{ 

        //    BaseGridViewCustomBindingHandlers<Tm_Role>.SetBindingData(state);

        //}


        public static void SetBindingData(GridViewModel state)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(sqlCriteria);
            var dataList = GetDataList(sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_Role_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(string sqlCriteria)
        {



            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM Tm_Role Tm_Role___  ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static List<Tm_Role_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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


            if (sqlSort == "")
            {
                sqlSort = " ORDER BY Tm_Role___.RoleName ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tm_Role___.* ")
                .Append("FROM Tm_Role Tm_Role___  ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append("OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<Tm_Role_View__> tm_Roles;


            tm_Roles = DbProvider.dbAppReadonly.FetchManyToOne<Tm_Role_View__, Tm_Role>(m => m.GetHashCode(), ssql);

            if (tm_Roles.Count == 0)
            {
                Tm_Role_View__ tm_Role = new Tm_Role_View__();
                tm_Roles.Add(tm_Role);
            }


            return tm_Roles;

        }

        

        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel(); 

          
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List Role";
            settings.KeyFieldName = "Id";
            //settings.Columns.Add("Id", "Id");
            settings.Columns.Add("RoleName");

            return settings;
        }

 
    }


}