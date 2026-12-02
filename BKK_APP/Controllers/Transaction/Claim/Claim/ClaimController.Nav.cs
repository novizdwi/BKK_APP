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

using Models.Transaction.Claim;
using Models._Utils;

namespace Controllers.Transaction.Claim
{
    public partial class ClaimController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            ClaimModel claimModel;
            claimService = new ClaimService();

            claimModel = claimService.NavFirst(userId);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }

            if (claimModel == null)
            {
                //claimModel = claimService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            ClaimModel claimModel;
            claimService = new ClaimService();

            claimModel = claimService.NavPrevious(userId, Id);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }

            if (claimModel == null)
            {
                //claimModel = claimService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            ClaimModel claimModel;
            claimService = new ClaimService();

            claimModel = claimService.NavNext(userId, Id);
            if (claimModel != null)
            {

                claimModel._FormMode = FormModeEnum.Edit;

            }

            if (claimModel == null)
            {
                //claimModel = claimService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            ClaimModel claimModel;
            claimService = new ClaimService();

            claimModel = claimService.NavLast(userId);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }

            if (claimModel == null)
            {
                //claimModel = claimService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }



    }
}