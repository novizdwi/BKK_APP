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

        string VIEW_DETAIL = "AdvanceRequest";
        string VIEW_FORM_PARTIAL = "Partial/AdvanceRequest_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/AdvanceRequest_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/AdvanceRequest_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        AdvanceRequestService advanceRequestService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0)
        {

            int userId = (int)Session["userId"];

            advanceRequestService = new AdvanceRequestService();
            AdvanceRequestModel advanceRequestModel;
            if (Id == 0)
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                advanceRequestService = new AdvanceRequestService();
                advanceRequestModel = advanceRequestService.GetById(userId,Id);
                if (advanceRequestModel != null)
                {
                    advanceRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, advanceRequestModel);
        }


        public ActionResult DetailPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceRequestModel advanceRequestModel;

            advanceRequestService = new AdvanceRequestService();

            if (Id == 0)
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                advanceRequestModel = advanceRequestService.GetById(userId, Id);
                if (advanceRequestModel != null)
                {
                    advanceRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceRequestModel advanceRequestModel)
        {
            int userId = (int)Session["userId"];

            advanceRequestModel._UserId = userId;
            advanceRequestService = new AdvanceRequestService();


            if (ModelState.IsValid)
            {
                long Id = advanceRequestService.Add(advanceRequestModel);

                advanceRequestModel = advanceRequestService.GetById(userId, Id);
                if (advanceRequestModel != null)
                {
                    advanceRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceRequestModel = advanceRequestService.GetNewModel(userId);
                    advanceRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceRequestModel advanceRequestModel)
        {
            int userId = (int)Session["userId"];

            advanceRequestModel._UserId = (int)Session["userId"];
            advanceRequestService = new AdvanceRequestService();
            advanceRequestModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                advanceRequestService.Update(advanceRequestModel);
                advanceRequestModel = advanceRequestService.GetById(userId, advanceRequestModel.Id);
                if (advanceRequestModel != null)
                {
                    advanceRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceRequestModel = advanceRequestService.GetNewModel(userId);
                    advanceRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;

            advanceRequestService = new AdvanceRequestService();
            advanceRequestService.Post(userId, Id);

            advanceRequestModel = advanceRequestService.GetById(userId, Id);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Approve(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;

            advanceRequestService = new AdvanceRequestService();
            advanceRequestService.Approve(userId, Id);

            advanceRequestModel = advanceRequestService.GetById(userId, Id);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Reject(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;

            advanceRequestService = new AdvanceRequestService();
            advanceRequestService.Reject(userId, Id);

            advanceRequestModel = advanceRequestService.GetById(userId, Id);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceRequestModel advanceRequestModel;

            advanceRequestService = new AdvanceRequestService();
            advanceRequestService.Cancel(userId, Id);

            advanceRequestModel = advanceRequestService.GetById(userId, Id);
            if (advanceRequestModel != null)
            {
                advanceRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceRequestModel = advanceRequestService.GetNewModel(userId);
                advanceRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceRequestModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceRequestService = new AdvanceRequestService();
            var models = advanceRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceRequestService = new AdvanceRequestService();
            var models = advanceRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}