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
using System.Data;
using System.Dynamic;

namespace Models._Cfl
{
    public class CflDynamic_ParamModel
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Sql { get; set; }
        public string IsMulti { get; set; }//"Y","N"
    }


    public class CflDynamic_Model
    {


        public static void SetBindingData(GridViewModel state, int userId, CflDynamic_ParamModel cflParam)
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

        public static void GetData(GridViewCustomBindingGetDataArgs e, IEnumerable dataList)
        {
            e.Data = dataList;
        }

        public static int GetRowCount(int userId, CflDynamic_ParamModel cflParam, string sqlCriteria)
        {

            var Cfl_Sql = cflParam.Sql;

            Cfl_Sql = Cfl_Sql.Replace("{DbSap}", DbProvider.dbSap_Name);
            Cfl_Sql = Cfl_Sql.Replace("{UserId}", userId.ToString());



            if (sqlCriteria != "")
            {
                sqlCriteria = " AND (" + sqlCriteria + ")";
            }

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM (" + Cfl_Sql + ") T0 ", new { UserId = userId })
                .Append("WHERE 1=1 ")
                .Append(sqlCriteria);

            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }


        public static IEnumerable GetDataList(int userId, CflDynamic_ParamModel cflDynamicParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
        {
            var Cfl_Sql = cflDynamicParam.Sql;

            Cfl_Sql = Cfl_Sql.Replace("{DbSap}", DbProvider.dbSap_Name);
            Cfl_Sql = Cfl_Sql.Replace("{UserId}", userId.ToString());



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
                .Append("SELECT * ")
                .Append("FROM (" + Cfl_Sql + ") T0 ", new { UserId = userId })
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

            var items = DbProvider.dbAppReadonly.Fetch<Object>(ssql);

            return items;

        }


        public static GridViewModel CreateGridViewModel()
        {


            var viewModel = new GridViewModel();

            return viewModel;
        }


        public static GridViewSettings CreateExportGridViewSettings(int userId, CflDynamic_ParamModel cflDynamicParam)
        {
            DataTable datatable = GetDataTable(userId, cflDynamicParam);

            GridViewSettings settings = new GridViewSettings();
            settings.Name = cflDynamicParam.Code;
            settings.KeyFieldName = "Key";


            for (int i = 0; i < datatable.Columns.Count; i++)
            {
                switch (datatable.Columns[i].DataType.ToString())
                {
                    case "System.DateTime":
                        var column = settings.Columns.Add(datatable.Columns[i].ColumnName);//.PropertiesEdit.DisplayFormatString = "dd/MM/yyyy";
                        column.PropertiesEdit.DisplayFormatString = "dd/MM/yyyy";

                        var arr = datatable.Columns[i].ColumnName.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                        if (arr.Length > 1)
                        {
                            column.Caption = arr[0];
                            if (arr[1].ToUpper() == "DATETIME")
                            {
                                column.PropertiesEdit.DisplayFormatString = "dd/MM/yyyy HH:mm:ss";
                            }

                        }
                        break;

                    case "System.Decimal":
                    case "System.Double":
                    case "System.Int16":
                    case "System.Int32":
                    case "System.Int64":
                    default:

                        settings.Columns.Add(datatable.Columns[i].ColumnName);

                        break;
                }


            }

            settings.Columns["Key"].Visible = false;


            return settings;
        }



        //Hanya untuk mengambil column apa saya yg ada di dalam query 
        //makanya hasilnya selalu RecordCount=0
        public static DataTable GetDataTable(int userId, CflDynamic_ParamModel cflDynamicParam)
        {
            var Cfl_Sql = cflDynamicParam.Sql;

            Cfl_Sql = Cfl_Sql.Replace("{DbSap}", DbProvider.dbSap_Name);
            Cfl_Sql = Cfl_Sql.Replace("{UserId}", userId.ToString());


            //----------------------------
            var ssqlDataTable = PetaPoco.Sql.Builder
                   .Append("SELECT * ")
                   .Append("FROM (" + Cfl_Sql + ") T0 ", new { UserId = userId })
                   .Append("WHERE 1=0 "
               );
            var dataTable = PetaPocoIduSqlRsExtensionsApp.IduGetDataTable(ssqlDataTable);
            //---------------------------- 

            return dataTable;

        }



    }


}