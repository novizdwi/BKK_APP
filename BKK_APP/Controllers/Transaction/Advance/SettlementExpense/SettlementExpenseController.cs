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

using Models.Transaction.SettlementExpense;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementExpenseController : BaseController
    {

        string VIEW_DETAIL = "SettlementExpense";
        string VIEW_FORM_PARTIAL = "Partial/SettlementExpense_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/SettlementExpense_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/SettlementExpense_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        SettlementExpenseService settlementExpenseService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {

            int userId = (int)Session["userId"];

            settlementExpenseService = new SettlementExpenseService();
            SettlementExpenseModel settlementExpenseModel;

            if (CopyFromForm == "SettlementRequest") //AdvanceExpense
            {
                ViewBag.initNew = true;

                settlementExpenseModel = settlementExpenseService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (settlementExpenseModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                settlementExpenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                    settlementExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    settlementExpenseService = new SettlementExpenseService();
                    settlementExpenseModel = settlementExpenseService.GetById(userId, Id);
                    if (settlementExpenseModel != null)
                    {
                        settlementExpenseModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return View(VIEW_DETAIL, settlementExpenseModel);
        }


        public ActionResult DetailPartial(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];


            SettlementExpenseModel settlementExpenseModel;

            settlementExpenseService = new SettlementExpenseService();

            if (CopyFromForm == "SettlementRequest") //AdvanceExpense
            {
                ViewBag.initNew = true;

                settlementExpenseModel = settlementExpenseService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (settlementExpenseModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                settlementExpenseModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                    settlementExpenseModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    settlementExpenseModel = settlementExpenseService.GetById(userId, Id);
                    if (settlementExpenseModel != null)
                    {
                        settlementExpenseModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementExpenseModel settlementExpenseModel)
        {
            int userId = (int)Session["userId"];

            settlementExpenseModel._UserId = userId;
            settlementExpenseService = new SettlementExpenseService();


            if (ModelState.IsValid)
            {
                long Id = settlementExpenseService.Add(settlementExpenseModel);

                settlementExpenseModel = settlementExpenseService.GetById(userId, Id);
                if (settlementExpenseModel != null)
                {
                    settlementExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                    settlementExpenseModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementExpenseModel settlementExpenseModel)
        {
            int userId = (int)Session["userId"];

            settlementExpenseModel._UserId = (int)Session["userId"];
            settlementExpenseService = new SettlementExpenseService();
            settlementExpenseModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                settlementExpenseService.Update(settlementExpenseModel);
                settlementExpenseModel = settlementExpenseService.GetById(userId, settlementExpenseModel.Id);
                if (settlementExpenseModel != null)
                {
                    settlementExpenseModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                    settlementExpenseModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementExpenseModel settlementExpenseModel;

            settlementExpenseService = new SettlementExpenseService();
            settlementExpenseService.Post(userId, Id);

            settlementExpenseModel = settlementExpenseService.GetById(userId, Id);
            if (settlementExpenseModel != null)
            {
                settlementExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                settlementExpenseModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementExpenseModel settlementExpenseModel;

            settlementExpenseService = new SettlementExpenseService();
            settlementExpenseService.Cancel(userId, Id);

            settlementExpenseModel = settlementExpenseService.GetById(userId, Id);
            if (settlementExpenseModel != null)
            {
                settlementExpenseModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                settlementExpenseModel = settlementExpenseService.GetNewModel(userId);
                settlementExpenseModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementExpenseModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementExpenseService = new SettlementExpenseService();
            var models = settlementExpenseService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementExpenseService = new SettlementExpenseService();
            var models = settlementExpenseService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}