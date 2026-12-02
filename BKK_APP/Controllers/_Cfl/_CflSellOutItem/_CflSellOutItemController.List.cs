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
    public partial class _CflSellOutItemController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflSellOutItem_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflSellOutItem_Panel_List_Partial";

        public CflSellOutItem_ParamModel GetParam(HttpRequestBase Request)
        {
            var cflParam = new CflSellOutItem_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];
            
            cflParam.IsMulti = Request["hidden_CflIsMulti"];

            var hidden_CflBpCode = (string)Request["hidden_CflBpCode"];

            cflParam.SqlWhere = string.Format(" AND Tm_SellOutItem___.BpCode = '{0}' ", hidden_CflBpCode);

            return cflParam;
        }

        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];

            var cflSellOutItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflSellOutItemParam.Name);
            ProcessCustomBinding(userId, cflSellOutItemParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];

            var cflSellOutItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflSellOutItemParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflSellOutItemParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering

        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];

            var cflSellOutItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflSellOutItemParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflSellOutItemParam, viewModel);
            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];

            var cflSellOutItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflSellOutItemParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflSellOutItemParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflSellOutItemList" + name);
            if (viewModel == null)
            {
                viewModel = CflSellOutItem_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflSellOutItem_ParamModel cflParam, GridViewModel viewModel)
        {

            CflSellOutItem_Model.SetBindingData(viewModel, userId, cflParam);  

           

        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];

            var cflSellOutItemParam = GetParam(Request); 

            var viewModel = GetListModel(cflSellOutItemParam.Name);
            ProcessCustomBinding(userId, cflSellOutItemParam, viewModel);

            ViewBag.viewModel = viewModel; 

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflSellOutItemParam);
        }

    }
}