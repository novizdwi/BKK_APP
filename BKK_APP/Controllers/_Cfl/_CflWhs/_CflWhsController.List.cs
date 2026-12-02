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
    public partial class _CflWhsController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflWhs_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflWhs_Panel_List_Partial";

        public CflWhs_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflWhs_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];
             

            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var CflWhsParam = GetParam(Request); 

            var viewModel = GetListModel(CflWhsParam.Name);
            ProcessCustomBinding(userId, CflWhsParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var CflWhsParam = GetParam(Request); 

            var viewModel = GetListModel(CflWhsParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, CflWhsParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering

        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var CflWhsParam = GetParam(Request); 

            var viewModel = GetListModel(CflWhsParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, CflWhsParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var CflWhsParam = GetParam(Request); 

            var viewModel = GetListModel(CflWhsParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, CflWhsParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflWhsList" + name);
            if (viewModel == null)
            {
                viewModel = CflWhs_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflWhs_ParamModel cflParam, GridViewModel viewModel)
        {

            CflWhs_Model.SetBindingData(viewModel, userId, cflParam);  

           

        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var CflWhsParam = GetParam(Request); 

            var viewModel = GetListModel(CflWhsParam.Name);
            ProcessCustomBinding(userId, CflWhsParam, viewModel);

            ViewBag.viewModel = viewModel; 

            return PartialView(VIEW_PANEL_LIST_PARTIAL, CflWhsParam);
        }

    }
}