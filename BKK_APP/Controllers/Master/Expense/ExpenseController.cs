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

        string VIEW_DETAIL = "Expense";
        string VIEW_FORM_PARTIAL = "Partial/Expense_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/Expense_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/Expense_Panel_List_Partial";

        ExpenseService expenseService; 

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        } 

        public ActionResult Detail(int Id =0)
        {

            expenseService = new ExpenseService();
            ExpenseModel expenseModel;
            if (Id == 0)
            { 
                expenseModel = expenseService.GetNewModel();
                expenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                expenseService = new ExpenseService();
                expenseModel = expenseService.GetById(Id);
                if (expenseModel != null)
                {
                    expenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, expenseModel);
        }


        public ActionResult DetailPartial(int Id = 0)
        {

            ExpenseModel expenseModel;

            expenseService = new ExpenseService();

            if (Id == 0)
            {
                expenseModel = expenseService.GetNewModel();
                expenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                expenseModel = expenseService.GetById(Id);
                if (expenseModel != null)
                {
                    expenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }

 

        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  ExpenseModel expenseModel)
        {
            expenseModel._UserId = (int)Session["userId"];
            expenseService = new ExpenseService();


            if (ModelState.IsValid)
            {
                //int Id = expenseService.Add(expenseModel);

                expenseService.Add(expenseModel);
                //expenseModel = expenseService.GetById(Id);
                //expenseModel._FormMode = Models.FormModeEnum.Edit;
                 expenseModel = expenseService.GetNewModel();
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            } 

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  ExpenseModel expenseModel)
        {
            expenseModel._UserId = (int)Session["userId"];
            expenseService = new ExpenseService();
            expenseModel._FormMode = FormModeEnum.Edit;

           
          
            if (ModelState.IsValid)
            {
                expenseService.Update(expenseModel);
                expenseModel = expenseService.GetById(expenseModel.Id);
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            } 

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Delete(int Id = 0)
        {
            int userId = (int)Session["userId"];
            expenseService = new ExpenseService();

            if (Id != 0)
            {
                expenseService = new ExpenseService();
                expenseService.DeleteById(userId,Id);

            }

            ExpenseModel expenseModel = new ExpenseModel();
            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        } 

    }
}