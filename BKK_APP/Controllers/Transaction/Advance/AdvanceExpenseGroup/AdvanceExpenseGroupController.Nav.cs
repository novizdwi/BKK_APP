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

using Models.Transaction.AdvanceExpenseGroup;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceExpenseGroupController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            AdvanceExpenseGroupModel advanceExpenseModel;
            advanceRequestGroupService = new AdvanceExpenseGroupService();

            advanceExpenseModel = advanceRequestGroupService.NavFirst(userId);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceExpenseModel == null)
            {
                //advanceExpenseModel = advanceRequestGroupService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceExpenseGroupModel advanceExpenseModel;
            advanceRequestGroupService = new AdvanceExpenseGroupService();

            advanceExpenseModel = advanceRequestGroupService.NavPrevious(userId, Id);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceExpenseModel == null)
            {
                //advanceExpenseModel = advanceRequestGroupService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            AdvanceExpenseGroupModel advanceExpenseModel;
            advanceRequestGroupService = new AdvanceExpenseGroupService();

            advanceExpenseModel = advanceRequestGroupService.NavNext(userId, Id);
            if (advanceExpenseModel != null)
            {

                advanceExpenseModel._FormMode = FormModeEnum.Edit;

            }

            if (advanceExpenseModel == null)
            {
                //advanceExpenseModel = advanceRequestGroupService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            AdvanceExpenseGroupModel advanceExpenseModel;
            advanceRequestGroupService = new AdvanceExpenseGroupService();

            advanceExpenseModel = advanceRequestGroupService.NavLast(userId);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceExpenseModel == null)
            {
                //advanceExpenseModel = advanceRequestGroupService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }



    }
}