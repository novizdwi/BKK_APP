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
    public partial class _CflAdvanceExpenseController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflAdvanceExpense_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflAdvanceExpense_Panel_List_Partial";

        public CflAdvanceExpense_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflAdvanceExpense_ParamModel();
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
                                                    " Tx_AdvanceExpense___.IsAfterPosted = 'Y' AND ISNULL(Tx_AdvanceExpense___.IsReadySettlement,'') = 'Y' ", hidden_CflDocId);
            }

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceExpenseParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceExpenseParam.Name);
            ProcessCustomBinding(userId, cflAdvanceExpenseParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceExpenseParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceExpenseParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflAdvanceExpenseParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceExpenseParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceExpenseParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflAdvanceExpenseParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceExpenseParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceExpenseParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflAdvanceExpenseParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflAdvanceExpenseList" + name);
            if (viewModel == null)
            {
                viewModel = CflAdvanceExpense_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflAdvanceExpense_ParamModel cflParam, GridViewModel viewModel)
        {
            CflAdvanceExpense_Model.SetBindingData(viewModel, userId, cflParam);

           


        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceExpenseParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceExpenseParam.Name);
            ProcessCustomBinding(userId, cflAdvanceExpenseParam, viewModel);

            ViewBag.viewModel = viewModel;

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflAdvanceExpenseParam);
        }

    }
}