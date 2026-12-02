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

using Models.Master.Expense;
using Models._Utils;

namespace Controllers.Master
{
    public partial class ExpenseController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            ExpenseModel expenseModel;
            expenseService = new ExpenseService();

            expenseModel = expenseService.NavFirst();
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit;
            }

            if (expenseModel == null)
            {
                //expenseModel = expenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(int Id = 0)
        {

            ExpenseModel expenseModel;
            expenseService = new ExpenseService();

            expenseModel = expenseService.NavPrevious(Id);
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit;
            }

            if (expenseModel == null)
            {
                //expenseModel = expenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(int Id = 0)
        {


            ExpenseModel expenseModel;
            expenseService = new ExpenseService();

            expenseModel = expenseService.NavNext(Id);
            if (expenseModel != null)
            {

                expenseModel._FormMode = FormModeEnum.Edit;

            }

            if (expenseModel == null)
            {
                //expenseModel = expenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            ExpenseModel expenseModel;
            expenseService = new ExpenseService();

            expenseModel = expenseService.NavLast();
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit; 
            }

            if (expenseModel == null)
            {
                //expenseModel = expenseService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }



    }
}