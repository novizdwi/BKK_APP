using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web.Mvc;
using System.Threading;
using Models;
using PetaPoco;

using System.Net;
using Models._Cfl;



namespace Controllers._Cfl
{
    public partial class _CflSettlementRequestController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflSettlementRequest_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflSettlementRequest_Panel_List_Partial";

        public CflSettlementRequest_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflSettlementRequest_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"]; 
            
            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            if (cflParam.Type == "SettlementExpense")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_SettlementRequest___.Status= 'Posted' AND Tx_SettlementRequest___.IsAfterPosted = 'Y' AND Tx_SettlementRequest___.IsReadySettlementExpense = 'Y'  " +
                                                    " AND Tx_SettlementRequest___.Id NOT IN (SELECT T0_.SettlementRequestId FROM Tx_SettlementExpense T0_ WHERE T0_.Status <> 'Cancel' ) ", hidden_CflDocId);
            }

            if (cflParam.Type == "SettlementInventory")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_SettlementRequest___.Status= 'Posted' AND Tx_SettlementRequest___.IsAfterPosted = 'Y' AND Tx_SettlementRequest___.IsReadySettlementInventory = 'Y' " +
                                                    " AND Tx_SettlementRequest___.Id NOT IN (SELECT T0_.SettlementRequestId FROM Tx_SettlementInventory T0_ WHERE T0_.Status <> 'Cancel' ) ", hidden_CflDocId);
            }

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflSettlementRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflSettlementRequestParam.Name);
            ProcessCustomBinding(userId, cflSettlementRequestParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflSettlementRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflSettlementRequestParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflSettlementRequestParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflSettlementRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflSettlementRequestParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflSettlementRequestParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflSettlementRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflSettlementRequestParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflSettlementRequestParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflSettlementRequestList" + name);
            if (viewModel == null)
            {
                viewModel = CflSettlementRequest_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflSettlementRequest_ParamModel cflParam, GridViewModel viewModel)
        {
            CflSettlementRequest_Model.SetBindingData(viewModel, userId, cflParam);

           


        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflSettlementRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflSettlementRequestParam.Name);
            ProcessCustomBinding(userId, cflSettlementRequestParam, viewModel);

            ViewBag.viewModel = viewModel;

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflSettlementRequestParam);
        }

    }
}