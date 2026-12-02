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

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            SellOutItemModel expenseModel;
            sellOutItemService = new SellOutItemService();

            expenseModel = sellOutItemService.NavFirst();
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit;
            }

            if (expenseModel == null)
            {
                //expenseModel = sellOutItemService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(int Id = 0)
        {

            SellOutItemModel expenseModel;
            sellOutItemService = new SellOutItemService();

            expenseModel = sellOutItemService.NavPrevious(Id);
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit;
            }

            if (expenseModel == null)
            {
                //expenseModel = sellOutItemService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(int Id = 0)
        {


            SellOutItemModel expenseModel;
            sellOutItemService = new SellOutItemService();

            expenseModel = sellOutItemService.NavNext(Id);
            if (expenseModel != null)
            {

                expenseModel._FormMode = FormModeEnum.Edit;

            }

            if (expenseModel == null)
            {
                //expenseModel = sellOutItemService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            SellOutItemModel expenseModel;
            sellOutItemService = new SellOutItemService();

            expenseModel = sellOutItemService.NavLast();
            if (expenseModel != null)
            {
                expenseModel._FormMode = FormModeEnum.Edit; 
            }

            if (expenseModel == null)
            {
                //expenseModel = sellOutItemService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, expenseModel);
        }



    }
}