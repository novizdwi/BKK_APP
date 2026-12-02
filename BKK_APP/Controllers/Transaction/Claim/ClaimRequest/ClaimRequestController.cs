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

using Models.Transaction.ClaimRequest;
using Models._Utils;

namespace Controllers.Transaction.Claim
{
    public partial class ClaimRequestController : BaseController
    {

        string VIEW_DETAIL = "ClaimRequest";
        string VIEW_FORM_PARTIAL = "Partial/ClaimRequest_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/ClaimRequest_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/ClaimRequest_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        ClaimRequestService claimRequestService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0)
        {

            int userId = (int)Session["userId"];

            claimRequestService = new ClaimRequestService();
            ClaimRequestModel ClaimRequestModel;
            if (Id == 0)
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                claimRequestService = new ClaimRequestService();
                ClaimRequestModel = claimRequestService.GetById(userId,Id);
                if (ClaimRequestModel != null)
                {
                    ClaimRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, ClaimRequestModel);
        }


        public ActionResult DetailPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];


            ClaimRequestModel ClaimRequestModel;

            claimRequestService = new ClaimRequestService();

            if (Id == 0)
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                ClaimRequestModel = claimRequestService.GetById(userId, Id);
                if (ClaimRequestModel != null)
                {
                    ClaimRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  ClaimRequestModel ClaimRequestModel)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel._UserId = userId;
            claimRequestService = new ClaimRequestService();


            if (ModelState.IsValid)
            {
                long Id = claimRequestService.Add(ClaimRequestModel);

                ClaimRequestModel = claimRequestService.GetById(userId, Id);
                if (ClaimRequestModel != null)
                {
                    ClaimRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    ClaimRequestModel = claimRequestService.GetNewModel(userId);
                    ClaimRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  ClaimRequestModel ClaimRequestModel)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel._UserId = (int)Session["userId"];
            claimRequestService = new ClaimRequestService();
            ClaimRequestModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                claimRequestService.Update(ClaimRequestModel);
                ClaimRequestModel = claimRequestService.GetById(userId, ClaimRequestModel.Id);
                if (ClaimRequestModel != null)
                {
                    ClaimRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    ClaimRequestModel = claimRequestService.GetNewModel(userId);
                    ClaimRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel ClaimRequestModel;

            claimRequestService = new ClaimRequestService();
            claimRequestService.Post(userId, Id);

            ClaimRequestModel = claimRequestService.GetById(userId, Id);
            if (ClaimRequestModel != null)
            {
                ClaimRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Approve(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel ClaimRequestModel;

            claimRequestService = new ClaimRequestService();
            claimRequestService.Approve(userId, Id);

            ClaimRequestModel = claimRequestService.GetById(userId, Id);
            if (ClaimRequestModel != null)
            {
                ClaimRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Reject(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel ClaimRequestModel;

            claimRequestService = new ClaimRequestService();
            claimRequestService.Reject(userId, Id);

            ClaimRequestModel = claimRequestService.GetById(userId, Id);
            if (ClaimRequestModel != null)
            {
                ClaimRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimRequestModel ClaimRequestModel;

            claimRequestService = new ClaimRequestService();
            claimRequestService.Cancel(userId, Id);

            ClaimRequestModel = claimRequestService.GetById(userId, Id);
            if (ClaimRequestModel != null)
            {
                ClaimRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                ClaimRequestModel = claimRequestService.GetNewModel(userId);
                ClaimRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, ClaimRequestModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            claimRequestService = new ClaimRequestService();
            var models = claimRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            claimRequestService = new ClaimRequestService();
            var models = claimRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }
    }
}