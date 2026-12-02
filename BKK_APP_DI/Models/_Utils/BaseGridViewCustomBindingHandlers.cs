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

namespace Models._Utils
{
    public static class BaseGridViewCustomBindingHandlers<T> where T : new()
    {

        public static void SetBindingData(GridViewModel state)
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = baseGetRowCount( sqlCriteria);
            var dataList = baseGetDataList( sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize);

            state.ProcessCustomBinding(
               new GridViewCustomBindingGetDataRowCountHandler(args =>
               {
                   baseGetDataRowCount(args, dataRowCount);
               }),
               new GridViewCustomBindingGetDataHandler(args =>
               {
                   baseGetData(args, dataList);
               })
           );

        }

        public static void baseGetDataRowCount(GridViewCustomBindingGetDataRowCountArgs e, int dataRowCount)
        {

            e.DataRowCount = dataRowCount;

        }


        public static void baseGetData(GridViewCustomBindingGetDataArgs e, List<T> dataList)
        { 
            e.Data = dataList;
        }

        public static int baseGetRowCount(string sqlCriteria)
        {


            string tableName = getTableName(); 

            int dataRowCount;

            if (sqlCriteria != "")
            {
                sqlCriteria = "WHERE " + sqlCriteria;

                var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM " + tableName + "  ")
                .Append(sqlCriteria);

                dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);
            }
            else
            {
                var ssql = PetaPoco.Sql.Builder
                .Append("SELECT  T0.rows ")
                .Append("FROM sysindexes T0 ")
                .Append("WHERE T0.id=OBJECT_ID('" + tableName + "') AND T0.indid<2 ");

                dataRowCount = DbProvider.dbApp.ExecuteScalar<int>(ssql);
            }


            return dataRowCount;

        }

       

        public static List<T> baseGetDataList(string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
        {


            string tableName = getTableName();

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
                sqlCriteria = "WHERE " + sqlCriteria;
            }


            if (sqlSort == "")
            {
                sqlSort = "ORDER BY (SELECT NULL) ";
            }
            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT * ")
                .Append("FROM " + tableName + "  ")
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append("OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<T> tm_Items;
            tm_Items = DbProvider.dbApp.Fetch<T>(ssql);


            if (tm_Items.Count == 0)
            {
                T tm_Item = new T();
                tm_Items.Add(tm_Item);
            }

            return tm_Items;

        }


        public static string getTableName()
        {
            System.Attribute[] attrs =
           System.Attribute.GetCustomAttributes(typeof(T));

            foreach (System.Attribute attr in attrs)
            {

                if (attr is TableNameAttribute)
                {
                    TableNameAttribute a = (TableNameAttribute)attr;
                    return a.Value;
                }
            }
            return "";
        }


    }


}