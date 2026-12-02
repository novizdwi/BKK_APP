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
using Models.Transaction.SettlementRequest;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementRequestController : BaseController
    {

        string VIEW_DETAIL = "SettlementRequest";
        string VIEW_FORM_PARTIAL = "Partial/SettlementRequest_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/SettlementRequest_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/SettlementRequest_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        SettlementRequestService settlementRequestService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0)
        {

            int userId = (int)Session["userId"];

            settlementRequestService = new SettlementRequestService();
            SettlementRequestModel SettlementRequestModel;
            if (Id == 0)
            {
                ViewBag.initNew = true;
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                settlementRequestService = new SettlementRequestService();
                SettlementRequestModel = settlementRequestService.GetById(userId,Id);
                if (SettlementRequestModel != null)
                {
                    SettlementRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, SettlementRequestModel);
        }


        //public ActionResult DetailPartial(long Id = 0)
        //{
        //    int userId = (int)Session["userId"];


        //    SettlementRequestModel SettlementRequestModel;

        //    SettlementRequestService = new SettlementRequestService();

        //    if (Id == 0)
        //    {
        //        SettlementRequestModel = SettlementRequestService.GetNewModel(userId);
        //        SettlementRequestModel._FormMode = FormModeEnum.New;
        //    }
        //    else
        //    {
        //        SettlementRequestModel = SettlementRequestService.GetById(userId, Id);
        //        if (SettlementRequestModel != null)
        //        {
        //            SettlementRequestModel._FormMode = FormModeEnum.Edit;
        //        }
        //        else
        //        {
        //            throw new Exception("[VALIDATION]-Data not exists");
        //        }
        //    }

        //    return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        //}

        public ActionResult DetailPartial(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];


            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();

            if (CopyFromForm == "AdvanceRequest")
            {
                ViewBag.initNew = true;

                SettlementRequestModel = settlementRequestService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (SettlementRequestModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                SettlementRequestModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                    SettlementRequestModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    SettlementRequestModel = settlementRequestService.GetById(userId, Id);
                    if (SettlementRequestModel != null)
                    {
                        SettlementRequestModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementRequestModel SettlementRequestModel)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel._UserId = userId;
            settlementRequestService = new SettlementRequestService();


            if (ModelState.IsValid)
            {
                long Id = settlementRequestService.Add(SettlementRequestModel);

                SettlementRequestModel = settlementRequestService.GetById(userId, Id);
                if (SettlementRequestModel != null)
                {
                    SettlementRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                    SettlementRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementRequestModel SettlementRequestModel)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel._UserId = (int)Session["userId"];
            settlementRequestService = new SettlementRequestService();
            SettlementRequestModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                settlementRequestService.Update(SettlementRequestModel);
                SettlementRequestModel = settlementRequestService.GetById(userId, SettlementRequestModel.Id);
                if (SettlementRequestModel != null)
                {
                    SettlementRequestModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                    SettlementRequestModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();
            settlementRequestService.Post(userId, Id);

            SettlementRequestModel = settlementRequestService.GetById(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Approve(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();
            settlementRequestService.Approve(userId, Id);

            SettlementRequestModel = settlementRequestService.GetById(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Reject(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();
            settlementRequestService.Reject(userId, Id);

            SettlementRequestModel = settlementRequestService.GetById(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();
            settlementRequestService.Cancel(userId, Id);

            SettlementRequestModel = settlementRequestService.GetById(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Waiting(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementRequestModel SettlementRequestModel;

            settlementRequestService = new SettlementRequestService();
            settlementRequestService.Waiting(userId, Id);

            SettlementRequestModel = settlementRequestService.GetById(userId, Id);
            if (SettlementRequestModel != null)
            {
                SettlementRequestModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SettlementRequestModel = settlementRequestService.GetNewModel(userId);
                SettlementRequestModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SettlementRequestModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementRequestService = new SettlementRequestService();
            var models = settlementRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementRequestService = new SettlementRequestService();
            var models = settlementRequestService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}