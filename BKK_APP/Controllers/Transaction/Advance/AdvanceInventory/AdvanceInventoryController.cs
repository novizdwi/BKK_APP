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

        string VIEW_DETAIL = "AdvanceInventory";
        string VIEW_FORM_PARTIAL = "Partial/AdvanceInventory_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/AdvanceInventory_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/AdvanceInventory_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        AdvanceInventoryService advanceInventoryService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {

            int userId = (int)Session["userId"];

            advanceInventoryService = new AdvanceInventoryService();
            AdvanceInventoryModel advanceInventoryModel;

            if (CopyFromForm == "AdvanceRequest")
            {
                ViewBag.initNew = true;

                advanceInventoryModel = advanceInventoryService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (advanceInventoryModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                advanceInventoryModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                    advanceInventoryModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceInventoryService = new AdvanceInventoryService();
                    advanceInventoryModel = advanceInventoryService.GetById(userId, Id);
                    if (advanceInventoryModel != null)
                    {
                        advanceInventoryModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return View(VIEW_DETAIL, advanceInventoryModel);
        }


        public ActionResult DetailPartial(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceInventoryModel advanceInventoryModel;

            advanceInventoryService = new AdvanceInventoryService();

            if (CopyFromForm == "AdvanceRequest")
            {
                ViewBag.initNew = true;

                advanceInventoryModel = advanceInventoryService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (advanceInventoryModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                advanceInventoryModel._FormMode = FormModeEnum.New;
            }
            else
            {

                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                    advanceInventoryModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceInventoryModel = advanceInventoryService.GetById(userId, Id);
                    if (advanceInventoryModel != null)
                    {
                        advanceInventoryModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceInventoryModel advanceInventoryModel)
        {
            int userId = (int)Session["userId"];

            advanceInventoryModel._UserId = userId;
            advanceInventoryService = new AdvanceInventoryService();


            if (ModelState.IsValid)
            {
                long Id = advanceInventoryService.Add(advanceInventoryModel);

                advanceInventoryModel = advanceInventoryService.GetById(userId, Id);
                if (advanceInventoryModel != null)
                {
                    advanceInventoryModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                    advanceInventoryModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceInventoryModel advanceInventoryModel)
        {
            int userId = (int)Session["userId"];

            advanceInventoryModel._UserId = (int)Session["userId"];
            advanceInventoryService = new AdvanceInventoryService();
            advanceInventoryModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                advanceInventoryService.Update(advanceInventoryModel);
                advanceInventoryModel = advanceInventoryService.GetById(userId, advanceInventoryModel.Id);
                if (advanceInventoryModel != null)
                {
                    advanceInventoryModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                    advanceInventoryModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceInventoryModel advanceInventoryModel;

            advanceInventoryService = new AdvanceInventoryService();
            advanceInventoryService.Post(userId, Id);

            advanceInventoryModel = advanceInventoryService.GetById(userId, Id);
            if (advanceInventoryModel != null)
            {
                advanceInventoryModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                advanceInventoryModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceInventoryModel advanceInventoryModel;

            advanceInventoryService = new AdvanceInventoryService();
            advanceInventoryService.Cancel(userId, Id);

            advanceInventoryModel = advanceInventoryService.GetById(userId, Id);
            if (advanceInventoryModel != null)
            {
                advanceInventoryModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceInventoryModel = advanceInventoryService.GetNewModel(userId);
                advanceInventoryModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceInventoryModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceInventoryService = new AdvanceInventoryService();
            var models = advanceInventoryService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceInventoryService = new AdvanceInventoryService();
            var models = advanceInventoryService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}