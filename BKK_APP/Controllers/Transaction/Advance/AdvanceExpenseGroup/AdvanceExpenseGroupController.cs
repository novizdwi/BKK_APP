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

        string VIEW_DETAIL = "AdvanceExpenseGroup";
        string VIEW_FORM_PARTIAL = "Partial/AdvanceExpenseGroup_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/AdvanceExpenseGroup_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/AdvanceExpenseGroup_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        AdvanceExpenseGroupService advanceRequestGroupService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {

            int userId = (int)Session["userId"];

            advanceRequestGroupService = new AdvanceExpenseGroupService();
            AdvanceExpenseGroupModel advanceExpenseModel;

            if (CopyFromForm == "AdvanceRequestGroup")
            {
                ViewBag.initNew = true;

                advanceExpenseModel = advanceRequestGroupService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (advanceExpenseModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                advanceExpenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceRequestGroupService = new AdvanceExpenseGroupService();
                    advanceExpenseModel = advanceRequestGroupService.GetById(userId, Id);
                    if (advanceExpenseModel != null)
                    {
                        advanceExpenseModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return View(VIEW_DETAIL, advanceExpenseModel);
        }


        public ActionResult DetailPartial(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];


            AdvanceExpenseGroupModel advanceExpenseModel;

            advanceRequestGroupService = new AdvanceExpenseGroupService();

            if (CopyFromForm == "AdvanceRequestGroup")
            {
                ViewBag.initNew = true;

                advanceExpenseModel = advanceRequestGroupService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (advanceExpenseModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                advanceExpenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceExpenseModel = advanceRequestGroupService.GetById(userId, Id);
                    if (advanceExpenseModel != null)
                    {
                        advanceExpenseModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceExpenseGroupModel advanceExpenseModel)
        {
            int userId = (int)Session["userId"];

            advanceExpenseModel._UserId = userId;
            advanceRequestGroupService = new AdvanceExpenseGroupService();


            if (ModelState.IsValid)
            {
                long Id = advanceRequestGroupService.Add(advanceExpenseModel);

                advanceExpenseModel = advanceRequestGroupService.GetById(userId, Id);
                if (advanceExpenseModel != null)
                {
                    advanceExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceExpenseGroupModel advanceExpenseModel)
        {
            int userId = (int)Session["userId"];

            advanceExpenseModel._UserId = (int)Session["userId"];
            advanceRequestGroupService = new AdvanceExpenseGroupService();
            advanceExpenseModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                advanceRequestGroupService.Update(advanceExpenseModel);
                advanceExpenseModel = advanceRequestGroupService.GetById(userId, advanceExpenseModel.Id);
                if (advanceExpenseModel != null)
                {
                    advanceExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceExpenseGroupModel advanceExpenseModel;

            advanceRequestGroupService = new AdvanceExpenseGroupService();
            advanceRequestGroupService.Post(userId, Id);

            advanceExpenseModel = advanceRequestGroupService.GetById(userId, Id);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                advanceExpenseModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceExpenseGroupModel advanceExpenseModel;

            advanceRequestGroupService = new AdvanceExpenseGroupService();
            advanceRequestGroupService.Cancel(userId, Id);

            advanceExpenseModel = advanceRequestGroupService.GetById(userId, Id);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceExpenseModel = advanceRequestGroupService.GetNewModel(userId);
                advanceExpenseModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceRequestGroupService = new AdvanceExpenseGroupService();
            var models = advanceRequestGroupService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceRequestGroupService = new AdvanceExpenseGroupService();
            var models = advanceRequestGroupService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}