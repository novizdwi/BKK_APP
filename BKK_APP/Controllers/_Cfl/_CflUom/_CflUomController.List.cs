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
    public partial class _CflUomController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflUom_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflUom_Panel_List_Partial";

        public CflUom_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflUom_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];
             

            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            var hidden_CflItemCode = (string)Request["hidden_CflItemCode"];

            cflParam.SqlWhere = string.Format(" AND " +
                                                " OITM___.ItemCode = '{0}' ", hidden_CflItemCode);

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflItemParam.Name);
            ProcessCustomBinding(userId, cflItemParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflItemParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflItemParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering

        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflItemParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflItemParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflItemParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflItemParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflUomList" + name);
            if (viewModel == null)
            {
                viewModel = CflUom_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflUom_ParamModel cflParam, GridViewModel viewModel)
        {

            CflUom_Model.SetBindingData(viewModel, userId, cflParam);  

           

        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflItemParam.Name);
            ProcessCustomBinding(userId, cflItemParam, viewModel);

            ViewBag.viewModel = viewModel; 

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflItemParam);
        }

    }
}