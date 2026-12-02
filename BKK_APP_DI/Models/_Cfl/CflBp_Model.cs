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
    public class CflBp_ParamModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Header { get; set; }
        public string SqlWhere { get; set; }
        public string IsMulti { get; set; }//"Y","N"
        public string BranchCode { get; set; }
    }

    public class CflBpModel_
    {
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string AddID { get; set; }
        public Int16? GroupNum { get; set; }
        public string Phone1 { get; set; }
        public string E_Mail { get; set; }
        public string Address { get; set; }
        public string LicTradNum { get; set; }
        

    }

    public class CflBpPaytoAddressModel_
    {
        public string City { get; set; }
    }


    public class CflBp_View__
    {
        public CflBpModel_ OCRD___ { get; set; }
        public CflBpPaytoAddressModel_ CRD1___ { get; set; }
    }

    public class CflBp_Model
    {
        public static void SetBindingData(GridViewModel state, int userId, CflBp_ParamModel cflBpParam )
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



        public static void GetData(GridViewCustomBindingGetDataArgs e, List<CflBp_View__> dataList)
        {

            e.Data = dataList;

        }

        public static int GetRowCount(int userId, CflBp_ParamModel cflBpParam, string sqlCriteria)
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
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OCRD OCRD___ (NOLOCK) ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.CRD1 CRD1___  (NOLOCK) ON CRD1___.AdresType='B' AND OCRD___.CardCode=CRD1___.CardCode AND OCRD___.BillToDef=CRD1___.[Address] ")
                .Append("WHERE 1=1 ")
                .Append(ssqlBranch)
                .Append(sqlCriteria);
            int dataRowCount;
            dataRowCount = DbProvider.dbAppReadonly.ExecuteScalar<int>(ssql);

            return dataRowCount;
        }

        public static List<CflBp_View__> GetDataList(int userId, CflBp_ParamModel cflBpParam, string sqlCriteria, string sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT OCRD___.CardCode, OCRD___.CardName, OCRD___.AddID ,OCRD___.GroupNum, OCRD___.Phone1 , OCRD___.E_Mail, OCRD___.Address, OCRD___.LicTradNum, CRD1___.City ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OCRD OCRD___   (NOLOCK) ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.CRD1 CRD1___   (NOLOCK) ON CRD1___.AdresType='B' AND OCRD___.CardCode=CRD1___.CardCode AND OCRD___.BillToDef=CRD1___.[Address] ")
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


            List<CflBp_View__> CflBps_;


            CflBps_ = DbProvider.dbAppReadonly.FetchManyToOne<CflBp_View__, CflBpModel_, CflBpPaytoAddressModel_>(m => m.GetHashCode(), ssql);

            if (CflBps_.Count == 0)
            {
                CflBp_View__ item = new CflBp_View__();
                CflBps_.Add(item);
            } 

            return CflBps_;

        }

        public static CflBp_View__ GetData(Sql sqlWhere)
        {
            var ssql = PetaPoco.Sql.Builder
               .Append("SELECT TOP 1 OCRD___.CardCode, OCRD___.CardName, OCRD___.AddID ,OCRD___.GroupNum, OCRD___.Phone1 , OCRD___.E_Mail, OCRD___.Address, OCRD___.LicTradNum, CRD1___.City ")
               .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OCRD OCRD___  (NOLOCK)  ")
               .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.CRD1 CRD1___  (NOLOCK) ON CRD1___.AdresType='B' AND OCRD___.CardCode=CRD1___.CardCode AND OCRD___.BillToDef=CRD1___.[Address] ")
               .Append(sqlWhere
           );

            var bps = DbProvider.dbAppReadonly.FetchManyToOne<CflBp_View__, CflBpModel_, CflBpPaytoAddressModel_>(m => m.GetHashCode(), ssql);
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

        public static GridViewSettings CreateExportGridViewSettings(CflBp_ParamModel cflBpParam)
        {

            GridViewSettings settings = new GridViewSettings();

            settings.Name = "List BP";

            if (cflBpParam.Header != "")
            {
                settings.Name = "List BP " + cflBpParam.Header;
            }

            settings.KeyFieldName = "OCRD___.CardCode";
            settings.Columns.Add("OCRD___.CardCode");
            settings.Columns.Add("OCRD___.CardName");

            return settings;
        }


        public static List<CflBp_View__> GetCustomersRange(ListEditItemsRequestedByFilterConditionEventArgs args, int userId, string cflType = "")
        {

            int PageSize = args.EndIndex - args.BeginIndex + 1;

            int PageIndex = args.BeginIndex / PageSize;


            var filter = args.Filter;


            var sqlWhere = PetaPoco.Sql.Builder
            .Append("AND OCRD___.CardName LIKE '%'+@0+'%' AND OCRD___.CardType='C' ", filter);

           

            var sqlOrder = PetaPoco.Sql.Builder
            .Append("ORDER BY OCRD___.CardName ");



            var model = Models._Cfl.CflBp_Model.GetDataList(userId, sqlWhere, sqlOrder, PageIndex, PageSize);


            return model;

        }




        public static CflBpModel_ GetCustomerById(ListEditItemRequestedByValueEventArgs args)
        {
            return null;
        }

        public static List<CflBp_View__> GetDataList(int userId, Sql sqlCriteria, Sql sqlSort, int PageIndex, int PageSize)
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
                .Append("SELECT OCRD___.CardCode, OCRD___.CardName, OCRD___.AddID ,OCRD___.GroupNum, OCRD___.Phone1 , OCRD___.E_Mail, OCRD___.Address, OCRD___.LicTradNum, CRD1___.City ")
                .Append("FROM [" + DbProvider.dbSap_Name + "].DBO.OCRD OCRD___  (NOLOCK)  ")
                .Append("LEFT JOIN [" + DbProvider.dbSap_Name + "].DBO.CRD1 CRD1___   (NOLOCK) ON CRD1___.AdresType='B' AND OCRD___.CardCode=CRD1___.CardCode AND OCRD___.BillToDef=CRD1___.[Address] ")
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


            List<CflBp_View__> CflBps_;


            CflBps_ = DbProvider.dbAppReadonly.FetchManyToOne<CflBp_View__, CflBpModel_, CflBpPaytoAddressModel_>(m => m.GetHashCode(), ssql);

            //if (CflBps_.Count == 0)
            //{
            //    CflBp_View__ item = new CflBp_View__();
            //    CflBps_.Add(item);
            //}

            return CflBps_;

        }


    }


}