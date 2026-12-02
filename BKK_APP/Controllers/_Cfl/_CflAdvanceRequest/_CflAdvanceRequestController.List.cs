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
    public partial class _CflAdvanceRequestController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflAdvanceRequest_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflAdvanceRequest_Panel_List_Partial";

        public CflAdvanceRequest_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflAdvanceRequest_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"]; 
            
            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            if (cflParam.Type == "AdvanceExpense")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequest___.Status= 'Posted' AND Tx_AdvanceRequest___.IsAfterPosted = 'Y' AND ISNULL(Tx_AdvanceRequest___.IsReadyAdvanceExpense,'')='Y' AND ISNULL(Tx_AdvanceRequest___.IsReadySettlement,'') <> 'Y' " +
                                                    " AND Tx_AdvanceRequest___.Id NOT IN (SELECT ISNULL(T0_.AdvanceRequestId,0) FROM Tx_AdvanceExpense T0_ WHERE T0_.Status <> 'Cancel') ", hidden_CflDocId);
            }

            if (cflParam.Type == "AdvanceInventory")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequest___.Status= 'Posted' AND Tx_AdvanceRequest___.IsAfterPosted = 'Y' AND ISNULL(Tx_AdvanceRequest___.IsReadyAdvanceInventory,'')='Y'  AND ISNULL(Tx_AdvanceRequest___.IsReadySettlement,'') <> 'Y' " +
                                                    " AND Tx_AdvanceRequest___.Id NOT IN (SELECT ISNULL(T0_.AdvanceRequestId,0) FROM Tx_AdvanceInventory T0_ WHERE T0_.Status <> 'Cancel') ", hidden_CflDocId);
            }

            if (cflParam.Type == "SettlementRequest")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequest___.Status= 'Posted' AND Tx_AdvanceRequest___.IsAfterPosted = 'Y' AND ( ISNULL( Tx_AdvanceRequest___.IsReadyAdvanceExpense,'') = 'N' OR ISNULL(Tx_AdvanceRequest___.IsReadyAdvanceInventory,'') = 'N' ) AND ISNULL(Tx_AdvanceRequest___.IsReadySettlement,'') = 'Y' " +
                                                    " AND Tx_AdvanceRequest___.Id NOT IN (SELECT ISNULL(T0_.AdvanceRequestId,0) FROM Tx_SettlementRequest T0_ WHERE T0_.Status <> 'Cancel') ", hidden_CflDocId);
            }

            if (cflParam.Type == "ClaimRequest")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequest___.Status= 'Posted' AND ( ISNULL( Tx_AdvanceRequest___.IsReadyAdvanceExpense,'') = 'N' OR ISNULL(Tx_AdvanceRequest___.IsReadyAdvanceInventory,'') = 'N' ) " +
                                                    " AND Tx_AdvanceRequest___.Id NOT IN (SELECT ISNULL(T0_.AdvanceRequestId,0) FROM Tx_ClaimRequest T0_ WHERE T0_.Status <> 'Cancel') ", hidden_CflDocId);
            }

            if (cflParam.Type == "AdvanceRequestGroup")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequest___.Status= 'Posted' AND Tx_AdvanceRequest___.IsAfterPosted = 'Y' AND ISNULL(Tx_AdvanceRequest___.IsReadyAdvanceExpense,'')='Y' AND ISNULL(Tx_AdvanceRequest___.IsReadySettlement,'') <> 'Y' " +
                                                    " AND ISNULL(\r\n\t(\r\n\t\tSELECT SUM(T0_.AmountTc) FROM Tx_AdvanceRequestGroup_Request T0_\r\n\t\tINNER JOIN Tx_AdvanceRequestGroup T1_ ON T1_.Id=T0_.Id\r\n\t\tWHERE T0_.BaseId=Tx_AdvanceRequest___.Id  AND T1_.Status NOT IN ('Cancel') \r\n\t)\t\r\n ,0)\r\n <\r\n ISNULL(\r\n\t(\r\n\t\tSELECT SUM(T0_.AmountTc) FROM Tx_AdvanceRequest_Expense T0_\r\n\t\tWHERE T0_.Id=Tx_AdvanceRequest___.Id\r\n\t)\t\r\n ,0) " +
                                                    " AND NOT EXISTS (\r\n SELECT T0_.BaseId FROM Tx_AdvanceRequestGroup_Request T0_\r\n INNER JOIN Tx_AdvanceRequestGroup T1_ ON T1_.Id=T0_.Id\r\n WHERE T0_.Id={0} AND T0_.BaseId=Tx_AdvanceRequest___.Id  AND T1_.Status NOT IN ('Cancel') \r\n )", hidden_CflDocId);
            }

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestParam.Name);
            ProcessCustomBinding(userId, cflAdvanceRequestParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflAdvanceRequestParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflAdvanceRequestParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflAdvanceRequestParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflAdvanceRequestList" + name);
            if (viewModel == null)
            {
                viewModel = CflAdvanceRequest_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflAdvanceRequest_ParamModel cflParam, GridViewModel viewModel)
        {
            CflAdvanceRequest_Model.SetBindingData(viewModel, userId, cflParam);

           


        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestParam.Name);
            ProcessCustomBinding(userId, cflAdvanceRequestParam, viewModel);

            ViewBag.viewModel = viewModel;

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflAdvanceRequestParam);
        }

    }
}