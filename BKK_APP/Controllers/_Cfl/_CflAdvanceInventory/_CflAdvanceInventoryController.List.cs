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
    public partial class _CflAdvanceInventoryController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflAdvanceInventory_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflAdvanceInventory_Panel_List_Partial";

        public CflAdvanceInventory_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflAdvanceInventory_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];

            if (cflParam.Type == "SettlementInventory")
            {
                var hidden_CflDocId = (string)Request["hidden_CflDocId"];
                hidden_CflDocId = hidden_CflDocId.Replace("'", "''");

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " Tx_AdvanceInventory___.IsAfterPosted = 'Y' AND ISNULL(Tx_AdvanceInventory___.IsReadySettlement,'') = 'Y'  ", hidden_CflDocId);
            }

            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceInventoryParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceInventoryParam.Name);
            ProcessCustomBinding(userId, cflAdvanceInventoryParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceInventoryParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceInventoryParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflAdvanceInventoryParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceInventoryParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceInventoryParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflAdvanceInventoryParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflAdvanceInventoryParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceInventoryParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflAdvanceInventoryParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflAdvanceInventoryList" + name);
            if (viewModel == null)
            {
                viewModel = CflAdvanceInventory_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflAdvanceInventory_ParamModel cflParam, GridViewModel viewModel)
        {
            CflAdvanceInventory_Model.SetBindingData(viewModel, userId, cflParam);

           


        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflAdvanceInventoryParam = GetParam(Request);

            var viewModel = GetListModel(cflAdvanceInventoryParam.Name);
            ProcessCustomBinding(userId, cflAdvanceInventoryParam, viewModel);

            ViewBag.viewModel = viewModel;

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflAdvanceInventoryParam);
        }

    }
}