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

using Models.Transaction.AdvanceInventory;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceInventoryController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            AdvanceInventoryModel advanceInventoryModel;
            advanceInventoryService = new AdvanceInventoryService();

            advanceInventoryModel = advanceInventoryService.NavFirst(userId);
            if (advanceInventoryModel != null)
            {
                advanceInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceInventoryModel == null)
            {
                //advanceInventoryModel = advanceInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceInventoryModel advanceInventoryModel;
            advanceInventoryService = new AdvanceInventoryService();

            advanceInventoryModel = advanceInventoryService.NavPrevious(userId, Id);
            if (advanceInventoryModel != null)
            {
                advanceInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceInventoryModel == null)
            {
                //advanceInventoryModel = advanceInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            AdvanceInventoryModel advanceInventoryModel;
            advanceInventoryService = new AdvanceInventoryService();

            advanceInventoryModel = advanceInventoryService.NavNext(userId, Id);
            if (advanceInventoryModel != null)
            {

                advanceInventoryModel._FormMode = FormModeEnum.Edit;

            }

            if (advanceInventoryModel == null)
            {
                //advanceInventoryModel = advanceInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            AdvanceInventoryModel advanceInventoryModel;
            advanceInventoryService = new AdvanceInventoryService();

            advanceInventoryModel = advanceInventoryService.NavLast(userId);
            if (advanceInventoryModel != null)
            {
                advanceInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceInventoryModel == null)
            {
                //advanceInventoryModel = advanceInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }



    }
}