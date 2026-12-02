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
    public partial class _CflEmployeeController : BaseController
    {
        string VIEW_LIST_PARTIAL = "Partial/_CflEmployee_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/_CflEmployee_Panel_List_Partial";

        public CflEmployee_ParamModel GetParam(HttpRequestBase Request, string branchCode)
        {
            var cflParam = new CflEmployee_ParamModel();
            cflParam.Type = Request["hidden_CflType"];
            cflParam.Name = Request["hidden_CflName"];
            cflParam.Header = Request["hidden_CflHeader"];
            cflParam.SqlWhere = Request["hidden_CflSqlWhere"];
            cflParam.IsMulti = Request["hidden_CflIsMulti"];
            cflParam.BranchCode = branchCode;
            
           

            return cflParam;
        }


        public ActionResult ListPartial()
        {
            int userId = (int)Session["userId"];
            string branchCode = (string)Session["branchCode"];

            var cflEmployeeParam = GetParam(Request, branchCode);  

            var viewModel = GetListModel(cflEmployeeParam.Name);
            ProcessCustomBinding(userId, cflEmployeeParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Paging
        public ActionResult ListPaging(GridViewPagerState pager)
        {
            int userId = (int)Session["userId"];
            string branchCode = (string)Session["branchCode"];

            var cflEmployeeParam = GetParam(Request, branchCode);  

            var viewModel = GetListModel(cflEmployeeParam.Name);
            viewModel.ApplyPagingState(pager);
            ProcessCustomBinding(userId, cflEmployeeParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Filtering 
        public ActionResult ListFiltering(GridViewFilteringState filteringState)
        {
            int userId = (int)Session["userId"];
            string branchCode = (string)Session["branchCode"];

            var cflEmployeeParam = GetParam(Request, branchCode);  

            var viewModel = GetListModel(cflEmployeeParam.Name);
            viewModel.ApplyFilteringState(filteringState);
            ProcessCustomBinding(userId, cflEmployeeParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }

        // Sorting
        public ActionResult ListSorting(GridViewColumnState column, bool reset)
        {
            int userId = (int)Session["userId"];
            string branchCode = (string)Session["branchCode"];

            var cflEmployeeParam = GetParam(Request, branchCode);  

            var viewModel = GetListModel(cflEmployeeParam.Name);
            viewModel.ApplySortingState(column, reset);
            ProcessCustomBinding(userId, cflEmployeeParam, viewModel);

            return PartialView(VIEW_LIST_PARTIAL, viewModel);
        }



        static GridViewModel GetListModel(string name)
        {
            var viewModel = GridViewExtension.GetViewModel("gvCflEmployeeList" + name);
            if (viewModel == null)
            {
                viewModel = CflEmployee_Model.CreateGridViewModel();
            }

            return viewModel;
        }

        static void ProcessCustomBinding(int userId, CflEmployee_ParamModel cflEmployeeParam, GridViewModel viewModel)
        { 

            CflEmployee_Model.SetBindingData(viewModel, userId, cflEmployeeParam ); 

        }

        public ActionResult PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            string branchCode = (string)Session["branchCode"];

            var cflEmployeeParam = GetParam(Request, branchCode);  

            var viewModel = GetListModel(cflEmployeeParam.Name);
            ProcessCustomBinding(userId, cflEmployeeParam, viewModel);

            ViewBag.viewModel = viewModel; 

            return PartialView(VIEW_PANEL_LIST_PARTIAL, cflEmployeeParam);
        }

    }
}