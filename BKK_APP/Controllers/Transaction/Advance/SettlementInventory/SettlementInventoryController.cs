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

using Models.Transaction.SettlementInventory;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementInventoryController : BaseController
    {

        string VIEW_DETAIL = "SettlementInventory";
        string VIEW_FORM_PARTIAL = "Partial/SettlementInventory_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/SettlementInventory_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/SettlementInventory_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        SettlementInventoryService settlementInventoryService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {

            int userId = (int)Session["userId"];

            settlementInventoryService = new SettlementInventoryService();
            SettlementInventoryModel settlementInventoryModel;

            if (CopyFromForm == "SettlementRequest") //AdvanceInventory
            {
                ViewBag.initNew = true;

                settlementInventoryModel = settlementInventoryService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (settlementInventoryModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                settlementInventoryModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                    settlementInventoryModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    settlementInventoryService = new SettlementInventoryService();
                    settlementInventoryModel = settlementInventoryService.GetById(userId, Id);
                    if (settlementInventoryModel != null)
                    {
                        settlementInventoryModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }

            return View(VIEW_DETAIL, settlementInventoryModel);
        }


        public ActionResult DetailPartial(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];


            SettlementInventoryModel settlementInventoryModel;

            settlementInventoryService = new SettlementInventoryService();


            if (CopyFromForm == "SettlementRequest") //AdvanceInventory
            {
                ViewBag.initNew = true;

                settlementInventoryModel = settlementInventoryService.GetCopyFrom(userId, CopyFromForm, CopyFromId);
                if (settlementInventoryModel == null)
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }

                settlementInventoryModel._FormMode = FormModeEnum.New;
            }
            else
            {
                if (Id == 0)
                {
                    ViewBag.initNew = true;

                    settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                    settlementInventoryModel._FormMode = FormModeEnum.New;
                }
                else
                {
                    settlementInventoryModel = settlementInventoryService.GetById(userId, Id);
                    if (settlementInventoryModel != null)
                    {
                        settlementInventoryModel._FormMode = FormModeEnum.Edit;
                    }
                    else
                    {
                        throw new Exception("[VALIDATION]-Data not exists");
                    }
                }
            }
            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementInventoryModel settlementInventoryModel)
        {
            int userId = (int)Session["userId"];

            settlementInventoryModel._UserId = userId;
            settlementInventoryService = new SettlementInventoryService();


            if (ModelState.IsValid)
            {
                long Id = settlementInventoryService.Add(settlementInventoryModel);

                settlementInventoryModel = settlementInventoryService.GetById(userId, Id);
                if (settlementInventoryModel != null)
                {
                    settlementInventoryModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                    settlementInventoryModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  SettlementInventoryModel settlementInventoryModel)
        {
            int userId = (int)Session["userId"];

            settlementInventoryModel._UserId = (int)Session["userId"];
            settlementInventoryService = new SettlementInventoryService();
            settlementInventoryModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                settlementInventoryService.Update(settlementInventoryModel);
                settlementInventoryModel = settlementInventoryService.GetById(userId, settlementInventoryModel.Id);
                if (settlementInventoryModel != null)
                {
                    settlementInventoryModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                    settlementInventoryModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementInventoryModel settlementInventoryModel;

            settlementInventoryService = new SettlementInventoryService();
            settlementInventoryService.Post(userId, Id);

            settlementInventoryModel = settlementInventoryService.GetById(userId, Id);
            if (settlementInventoryModel != null)
            {
                settlementInventoryModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                settlementInventoryModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            SettlementInventoryModel settlementInventoryModel;

            settlementInventoryService = new SettlementInventoryService();
            settlementInventoryService.Cancel(userId, Id);

            settlementInventoryModel = settlementInventoryService.GetById(userId, Id);
            if (settlementInventoryModel != null)
            {
                settlementInventoryModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                settlementInventoryModel = settlementInventoryService.GetNewModel(userId);
                settlementInventoryModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementInventoryService = new SettlementInventoryService();
            var models = settlementInventoryService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            settlementInventoryService = new SettlementInventoryService();
            var models = settlementInventoryService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }

    }
}