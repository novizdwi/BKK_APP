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

using Models.Transaction.SettlementExpense;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementExpenseController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            SettlementExpenseModel settlementExpenseModel;
            settlementExpenseService = new SettlementExpenseService();

            settlementExpenseModel = settlementExpenseService.NavFirst(userId);
            if (settlementExpenseModel != null)
            {
                settlementExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementExpenseModel == null)
            {
                //settlementExpenseModel = settlementExpenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            SettlementExpenseModel settlementExpenseModel;
            settlementExpenseService = new SettlementExpenseService();

            settlementExpenseModel = settlementExpenseService.NavPrevious(userId, Id);
            if (settlementExpenseModel != null)
            {
                settlementExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementExpenseModel == null)
            {
                //settlementExpenseModel = settlementExpenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            SettlementExpenseModel settlementExpenseModel;
            settlementExpenseService = new SettlementExpenseService();

            settlementExpenseModel = settlementExpenseService.NavNext(userId, Id);
            if (settlementExpenseModel != null)
            {

                settlementExpenseModel._FormMode = FormModeEnum.Edit;

            }

            if (settlementExpenseModel == null)
            {
                //settlementExpenseModel = settlementExpenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            SettlementExpenseModel settlementExpenseModel;
            settlementExpenseService = new SettlementExpenseService();

            settlementExpenseModel = settlementExpenseService.NavLast(userId);
            if (settlementExpenseModel != null)
            {
                settlementExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementExpenseModel == null)
            {
                //settlementExpenseModel = settlementExpenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }



    }
}