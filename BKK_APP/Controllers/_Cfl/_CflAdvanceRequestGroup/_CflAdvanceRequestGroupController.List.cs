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
    public partial class _CflAdvanceRequestGroupController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflAdvanceRequestGroup_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflAdvanceRequestGroup_Panel_List_Partial";

        public CflAdvanceRequestGroup_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflAdvanceRequestGroup_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"]; 
            
            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            if (cflParam.Type == "AdvanceExpenseGroup")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceRequestGroup___.IsAfterPosted = 'Y' " +
                                                    "AND NOT EXISTS(SELECT BaseId FROM Tx_AdvanceExpenseGroup WHERE Status NOT IN ('Cancel') " +
                                                    "AND BaseId=Tx_AdvanceRequestGroup___.Id) ", hidden_CflDocId);
            }

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestGroupParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestGroupParam.Name);
            ProcessCustomBinding(userId, cflAdvanceRequestGroupParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestGroupParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestGroupParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflAdvanceRequestGroupParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestGroupParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestGroupParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflAdvanceRequestGroupParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestGroupParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestGroupParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflAdvanceRequestGroupParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflAdvanceRequestGroupList" + name);
            if (viewModel == null)
            {
                viewModel = CflAdvanceRequestGroup_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflAdvanceRequestGroup_ParamModel cflParam, GridViewModel viewModel)
        {
            CflAdvanceRequestGroup_Model.SetBindingData(viewModel, userId, cflParam);

           


        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceRequestGroupParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceRequestGroupParam.Name);
            ProcessCustomBinding(userId, cflAdvanceRequestGroupParam, viewModel);

            ViewBag.viewModel = viewModel;

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflAdvanceRequestGroupParam);
        }

    }
}