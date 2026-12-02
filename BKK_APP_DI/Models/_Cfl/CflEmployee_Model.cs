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
    public class CflEmployee_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
        public string BranchCode { get; set; }
    }

    public class CflEmployeeModel_
    {
        public int empID { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        
        

    }

   

    public class CflEmployee_View__
    {
        public CflEmployeeModel_ OHEM___ { get; set; }
    }

    public class CflEmployee_Model
    {
        public static void SetBindingData(GridViewModel state, int userId, CflEmployee_ParamModel cflBpParam )
        {
            string sqlCriteria = GetSqlFromGridViewModelState.getSqlCriteria(state);
            string sqlSort = GetSqlFromGridViewModelState.getSqlSort(state);

            var dataRowCount = GetRowCount(userId, cflBpParam, sqlCriteria);
            var dataList = GetDataList(userId, cflBpParam, sqlCriteria, sqlSort, state.Pager.PageIndex, state.Pager.PageSize); 
            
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



        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflEmployee_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(int userId, CflEmployee_ParamModel cflBpParam, string sqlCriteria)
        {

            if (sqlCriteria != "")
            {
                sqlCriteria = " AND ( " + sqlCriteria + " )";
            }

            if (cflBpParam.SqlWhere != "")
            {
                sqlCriteria = cflBpParam.SqlWhere + sqlCriteria;
            }

            var ssqlBranch = PetaPoco.Sql.Builder
                .Append("");

            

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT COUNT(*) AS IDU ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OHEM OHEM___ (NOLOCK) ")
                .Append("WHERE 1=1 ")
                .Append(ssqlBranch)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflEmployee_View__> GetDataList(int userId, CflEmployee_ParamModel cflBpParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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

            if (cflBpParam.SqlWhere != "")
            {
                sqlCriteria = cflBpParam.SqlWhere + sqlCriteria;
            }

            if (sqlSort == "")
            {
                sqlSort = " ORDER BY (SELECT NULL) ";
            }

            var ssqlBranch = PetaPoco.Sql.Builder
               .Append("");

            

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OHEM___.empID, OHEM___.firstName, OHEM___.middleName ,OHEM___.lastName ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OHEM OHEM___   (NOLOCK) ")
                .Append("WHERE 1=1 ")
                .Append(ssqlBranch)
                .Append(sqlCriteria)
                .Append(sqlSort)
                .Append(" OFFSET @start ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE)",
                new
                {
                    start = (PageIndex) * PageSize,
                    pageSize = PageSize
                }
            );


            List<CflEmployee_View__> CflEmployees_;


            CflEmployees_ = DbProvider.dbAppReadonly.FetchManyToOne<CflEmployee_View__, CflEmployeeModel_>(m => m.GetHashCode(), ssql);

            if (CflEmployees_.Count == 0)
            {
                CflEmployee_View__ item = new CflEmployee_View__();
                CflEmployees_.Add(item);
            } 

            return CflEmployees_;

        }

        public static CflEmployee_View__ GetData(Sql sqlWhere)
        {
            var ssql = PetaPoco.Sql.Builder
               .Append("SELECT TOP 1 OHEM___.empID, OHEM___.firstName, OHEM___.middleName ,OHEM___.lastName ")
               .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OHEM OHEM___  (NOLOCK)  ")
               .Append(sqlWhere
           );

            var bps = DbProvider.dbAppReadonly.FetchManyToOne<CflEmployee_View__, CflEmployeeModel_>(m => m.GetHashCode(), ssql);
            if (bps.Count > 0)
            {
                return bps[0];
            }
            else
            {
                return null;
            }
        }


        public static GridViewModel CreateGridViewModel()
        {
            var viewModel = new GridViewModel();

            return viewModel;
        }

        public static GridViewSettings CreateExportGridViewSettings(CflEmployee_ParamModel cflBpParam)
        {

            GridViewSettings settings = new GridViewSettings();

            settings.Name = "List Employee";

            if (cflBpParam.Header != "")
            {
                settings.Name = "List Employee " + cflBpParam.Header;
            }

            settings.KeyFieldName = "OHEM___.empID";
            settings.Columns.Add("OHEM___.empID");
            settings.Columns.Add("OHEM___.firstName");

            return settings;
        }


        public static List<CflEmployee_View__> GetCustomersRange(ListEditItemsRequestedByFilterConditionEventArgs args, int userId, string cflType = "")
        {

            int PageSize = args.EndIndex - args.BeginIndex + 1;

            int PageIndex = args.BeginIndex / PageSize;


            var filter = args.Filter;


            var sqlWhere = PetaPoco.Sql.Builder
            .Append("AND OHEM___.firstName LIKE '%'+@0+'%' ", filter);

           

            var sqlOrder = PetaPoco.Sql.Builder
            .Append("ORDER BY OHEM___.firstName ");



            var model = Models._Cfl.CflEmployee_Model.GetDataList(userId, sqlWhere, sqlOrder, PageIndex, PageSize);


            return model;

        }




        public static CflEmployeeModel_ GetCustomerById(ListEditItemRequestedByValueEventArgs args)
        {
            return null;
        }

        public static List<CflEmployee_View__> GetDataList(int userId, Sql sqlCriteria, Sql sqlSort, int PageIndex, int PageSize)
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

            var ssqlBranch = PetaPoco.Sql.Builder
               .Append(""); 

            var ssql = PetaPoco.Sql.Builder
                .Append("SELECT OHEM___.empID, OHEM___.firstName, OHEM___.middleName ,OHEM___.lastName")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OHEM OHEM___  (NOLOCK)  ")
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


            List<CflEmployee_View__> CflEmployees_;


            CflEmployees_ = DbProvider.dbAppReadonly.FetchManyToOne<CflEmployee_View__, CflEmployeeModel_>(m => m.GetHashCode(), ssql);

            //if (CflEmployees_.Count == 0)
            //{
            //    CflEmployee_View__ item = new CflEmployee_View__();
            //    CflEmployees_.Add(item);
            //}

            return CflEmployees_;

        }


    }


}