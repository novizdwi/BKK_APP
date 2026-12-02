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

using Models.Transaction.SettlementRequest;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementRequestController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;
            settlementRequestService = new SettlementRequestService();

            SettlementRequestModel = settlementRequestService.NavFirst(userId);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (SettlementRequestModel == null)
            {
                //SettlementRequestModel = SettlementRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            SettlementRequestModel SettlementRequestModel;
            settlementRequestService = new SettlementRequestService();

            SettlementRequestModel = settlementRequestService.NavPrevious(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (SettlementRequestModel == null)
            {
                //SettlementRequestModel = SettlementRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            SettlementRequestModel SettlementRequestModel;
            settlementRequestService = new SettlementRequestService();

            SettlementRequestModel = settlementRequestService.NavNext(userId, Id);
            if (SettlementRequestModel != null)
            {

                SettlementRequestModel._FormMode = FormModeEnum.Edit;

            }

            if (SettlementRequestModel == null)
            {
                //SettlementRequestModel = SettlementRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;
            settlementRequestService = new SettlementRequestService();

            SettlementRequestModel = settlementRequestService.NavLast(userId);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }

            if (SettlementRequestModel == null)
            {
                //SettlementRequestModel = SettlementRequestService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }



    }
}