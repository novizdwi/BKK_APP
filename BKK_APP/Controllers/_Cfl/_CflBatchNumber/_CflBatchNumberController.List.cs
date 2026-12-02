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
    public partial class _CflBatchNumberController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflBatchNumber_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflBatchNumber_Panel_List_Partial";

        public CflBatchNumber_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflBatchNumber_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];
             

            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            if (cflParam.Type == "AdvanceInventory")
            {
                var hidden_CflItemCode = (string)Request["hidden_CflItemCode"];
                var hidden_CflWhsCode = (string)Request["hidden_CflWhsCode"];

                cflParam.SqlWhere = string.Format(" AND " +
                                                    " OBTN___.ItemCode = '{0}' AND OBTQ___.WhsCode = '{1}'", hidden_CflItemCode,hidden_CflWhsCode);
            }

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var CflBatchNumberParam = GetParam(Request); 

            var viewModel = GetListModel(CflBatchNumberParam.Name);
            ProcessCustomBinding(userId, CflBatchNumberParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var CflBatchNumberParam = GetParam(Request); 

            var viewModel = GetListModel(CflBatchNumberParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, CflBatchNumberParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering

        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var CflBatchNumberParam = GetParam(Request); 

            var viewModel = GetListModel(CflBatchNumberParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, CflBatchNumberParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var CflBatchNumberParam = GetParam(Request); 

            var viewModel = GetListModel(CflBatchNumberParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, CflBatchNumberParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflBatchNumberList" + name);
            if (viewModel == null)
            {
                viewModel = CflBatchNumber_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflBatchNumber_ParamModel cflParam, GridViewModel viewModel)
        {

            CflBatchNumber_Model.SetBindingData(viewModel, userId, cflParam);  

           

        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var CflBatchNumberParam = GetParam(Request); 

            var viewModel = GetListModel(CflBatchNumberParam.Name);
            ProcessCustomBinding(userId, CflBatchNumberParam, viewModel);

            ViewBag.viewModel = viewModel; 

            return PartialView(VIEW_PANEL_LIST_PARTIAL, CflBatchNumberParam);
        }

    }
}