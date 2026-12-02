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

using Models.Transaction.AdvanceExpense;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceExpenseController : BaseController
    {

        string VIEW_DETAIL = "AdvanceExpense";
        string VIEW_FORM_PARTIAL = "Partial/AdvanceExpense_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/AdvanceExpense_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/AdvanceExpense_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        AdvanceExpenseService advanceExpenseService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {

            int userId = (int)Session["userId"];

            advanceExpenseService = new AdvanceExpenseService();
            AdvanceExpenseModel advanceExpenseModel;

            if (CopyFromForm == "AdvanceRequest")
            {
                ViewBag.initNew = true;

                advanceExpenseModel = advanceExpenseService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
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

                    advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceExpenseService = new AdvanceExpenseService();
                    advanceExpenseModel = advanceExpenseService.GetById(userId, Id);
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


            AdvanceExpenseModel advanceExpenseModel;

            advanceExpenseService = new AdvanceExpenseService();

            if (CopyFromForm == "AdvanceRequest")
            {
                ViewBag.initNew = true;

                advanceExpenseModel = advanceExpenseService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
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

                    advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
                    advanceExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    advanceExpenseModel = advanceExpenseService.GetById(userId, Id);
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
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceExpenseModel advanceExpenseModel)
        {
            int userId = (int)Session["userId"];

            advanceExpenseModel._UserId = userId;
            advanceExpenseService = new AdvanceExpenseService();


            if (ModelState.IsValid)
            {
                long Id = advanceExpenseService.Add(advanceExpenseModel);

                advanceExpenseModel = advanceExpenseService.GetById(userId, Id);
                if (advanceExpenseModel != null)
                {
                    advanceExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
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
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  AdvanceExpenseModel advanceExpenseModel)
        {
            int userId = (int)Session["userId"];

            advanceExpenseModel._UserId = (int)Session["userId"];
            advanceExpenseService = new AdvanceExpenseService();
            advanceExpenseModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                advanceExpenseService.Update(advanceExpenseModel);
                advanceExpenseModel = advanceExpenseService.GetById(userId, advanceExpenseModel.Id);
                if (advanceExpenseModel != null)
                {
                    advanceExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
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

            AdvanceExpenseModel advanceExpenseModel;

            advanceExpenseService = new AdvanceExpenseService();
            advanceExpenseService.Post(userId, Id);

            advanceExpenseModel = advanceExpenseService.GetById(userId, Id);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
                advanceExpenseModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, advanceExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            AdvanceExpenseModel advanceExpenseModel;

            advanceExpenseService = new AdvanceExpenseService();
            advanceExpenseService.Cancel(userId, Id);

            advanceExpenseModel = advanceExpenseService.GetById(userId, Id);
            if (advanceExpenseModel != null)
            {
                advanceExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                advanceExpenseModel = advanceExpenseService.GetNewModel(userId);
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

            advanceExpenseService = new AdvanceExpenseService();
            var models = advanceExpenseService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            advanceExpenseService = new AdvanceExpenseService();
            var models = advanceExpenseService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}