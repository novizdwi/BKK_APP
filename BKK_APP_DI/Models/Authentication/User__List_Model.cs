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

namespace Models.Authentication.User
{

    public class Tm_User_View__
    {
        public Tm_User Tm_User___ { get; set; }
        public Tm_Role Tm_Role___ { get; set; }
    }

    public class User__List_Model
    { 

        public static void SetBindingData(GridViewModel state )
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


        public static void GetData(GridViewCustomBindingGetDataArgs e, List<Tm_User_View__> dataList)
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
                .Append("FROM Tm_User Tm_User___  ")
                .Append("LEFT JOIN Tm_Role Tm_Role___  ON Tm_User___.RoleId=Tm_Role___.Id ")
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<Tm_User_View__> GetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                sqlSort = " ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT Tm_User___.*, Tm_Role___.* ")
                .Append("FROM Tm_User Tm_User___  ")
                .Append("LEFT JOIN Tm_Role Tm_Role___   ON Tm_User___.RoleId=Tm_Role___.Id ")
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


            List<Tm_User_View__> tm_Items;


            tm_Items = DbProvider.dbApp.FetchManyToOne<Tm_User_View__, Tm_User, Tm_Role>(m => m.GetHashCode(), ssql);

            if (tm_Items.Count == 0)
            {
                Tm_User_View__ tm_Item = new Tm_User_View__();
                tm_Items.Add(tm_Item);
            }


            return tm_Items;

        }



        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

          
            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings()
        {

            GridViewSettings settings = new GridViewSettings();
            settings.Name = "List User";
            settings.KeyFieldName = "Tm_User___.UserId";
            settings.Columns.Add("Tm_User___.UserId");
            settings.Columns.Add("Tm_User___.FirstName");
            settings.Columns.Add("Tm_User___.MidleName");
            settings.Columns.Add("Tm_User___.LastName");
            settings.Columns.Add("Tm_User___.Email");
            settings.Columns.Add("Tm_Role___.RoleName");

            return settings;
        }

    }


}