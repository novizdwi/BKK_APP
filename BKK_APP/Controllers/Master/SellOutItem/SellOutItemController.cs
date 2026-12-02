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

using Models.Master.SellOutItem;
using Models._Utils;

namespace Controllers.Master
{
    public partial class SellOutItemController : BaseController
    {

        string VIEW_DETAIL = "SellOutItem";
        string VIEW_FORM_PARTIAL = "Partial/SellOutItem_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/SellOutItem_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/SellOutItem_Panel_List_Partial";

        SellOutItemService sellOutItemService; 

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        } 

        public ActionResult Detail(int Id =0)
        {

            sellOutItemService = new SellOutItemService();
            SellOutItemModel expenseModel;
            if (Id == 0)
            { 
                expenseModel = sellOutItemService.GetNewModel();
                expenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                sellOutItemService = new SellOutItemService();
                expenseModel = sellOutItemService.GetById(Id);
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

            SellOutItemModel expenseModel;

            sellOutItemService = new SellOutItemService();

            if (Id == 0)
            {
                expenseModel = sellOutItemService.GetNewModel();
                expenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                expenseModel = sellOutItemService.GetById(Id);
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
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  SellOutItemModel expenseModel)
        {
            expenseModel._UserId = (int)Session["userId"];
            sellOutItemService = new SellOutItemService();


            if (ModelState.IsValid)
            {
                //int Id = sellOutItemService.Add(expenseModel);

                sellOutItemService.Add(expenseModel);
                //expenseModel = sellOutItemService.GetById(Id);
                //expenseModel._FormMode = Models.FormModeEnum.Edit;
                 expenseModel = sellOutItemService.GetNewModel();
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            } 

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  SellOutItemModel expenseModel)
        {
            expenseModel._UserId = (int)Session["userId"];
            sellOutItemService = new SellOutItemService();
            expenseModel._FormMode = FormModeEnum.Edit;

           
          
            if (ModelState.IsValid)
            {
                sellOutItemService.Update(expenseModel);
                expenseModel = sellOutItemService.GetById(expenseModel.Id);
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

            sellOutItemService = new SellOutItemService();

            if (Id != 0)
            {
                sellOutItemService = new SellOutItemService();
                sellOutItemService.DeleteById(Id);

            }

            SellOutItemModel expenseModel = new SellOutItemModel();
            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        } 

    }
}