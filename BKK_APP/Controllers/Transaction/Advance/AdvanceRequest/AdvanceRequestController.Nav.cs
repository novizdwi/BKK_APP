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

using Models.Transaction.AdvanceRequest;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceRequestController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;
            advanceRequestService = new AdvanceRequestService();

            advanceRequestModel = advanceRequestService.NavFirst(userId);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceRequestModel == null)
            {
                //advanceRequestModel = advanceRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceRequestModel advanceRequestModel;
            advanceRequestService = new AdvanceRequestService();

            advanceRequestModel = advanceRequestService.NavPrevious(userId, Id);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceRequestModel == null)
            {
                //advanceRequestModel = advanceRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            AdvanceRequestModel advanceRequestModel;
            advanceRequestService = new AdvanceRequestService();

            advanceRequestModel = advanceRequestService.NavNext(userId, Id);
            if (advanceRequestModel != null)
            {

                advanceRequestModel._FormMode = FormModeEnum.Edit;

            }

            if (advanceRequestModel == null)
            {
                //advanceRequestModel = advanceRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;
            advanceRequestService = new AdvanceRequestService();

            advanceRequestModel = advanceRequestService.NavLast(userId);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (advanceRequestModel == null)
            {
                //advanceRequestModel = advanceRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }



    }
}