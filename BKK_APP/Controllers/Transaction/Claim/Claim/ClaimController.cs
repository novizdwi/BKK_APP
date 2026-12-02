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
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;

namespace Controllers.Transaction.Claim
{
    public partial class ClaimController : BaseController
    {

        string VIEW_DETAIL = "Claim";
        string VIEW_FORM_PARTIAL = "Partial/Claim_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/Claim_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/Claim_Panel_List_Partial";

        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        ClaimService claimService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        //public ActionResult Detail(long Id = 0)
        //{

        //    int userId = (int)Session["userId"];

        //    claimService = new ClaimService();
        //    ClaimModel claimModel;
        //    if (Id == 0)
        //    {
        //        claimModel = claimService.GetNewModel(userId);
        //        claimModel._FormMode = FormModeEnum.New;
        //    }
        //    else
        //    {
        //        claimService = new ClaimService();
        //        claimModel = claimService.GetById(userId,Id);
        //        if (claimModel != null)
        //        {
        //            claimModel._FormMode = FormModeEnum.Edit;
        //        }
        //        else
        //        {
        //            throw new Exception("[VALIDATION]-Data not exists");
        //        }
        //    }

        //    return View(VIEW_DETAIL, claimModel);
        //}


        public ActionResult Detail(long Id = 0, string CopyFromForm = "", long CopyFromId = 0)
        {
            int userId = (int)Session["userId"];

            claimService = new ClaimService();
            ClaimModel claimModel;

            if (Id == 0)
            {
                ViewBag.initNew = true;

                claimModel = claimService.GetNewModel(userId);
                claimModel._FormMode = FormModeEnum.New;
            }
            else
            {
                claimService = new ClaimService();
                claimModel = claimService.GetById(userId, Id);
                if (claimModel != null)
                {
                    claimModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, claimModel);
        }

        public ActionResult DetailPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];

            ClaimModel claimModel;
            claimService = new ClaimService();
            if (Id == 0)
            {
                ViewBag.initNew = true;

                claimModel = claimService.GetNewModel(userId);
                claimModel._FormMode = FormModeEnum.New;
            }
            else
            {
                claimModel = claimService.GetById(userId, Id);
                if (claimModel != null)
                {
                    claimModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }
            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }
        public ContentResult ChooseExpense(long Id, String[] Data)
        {
            int userId = (int)Session["userId"];
            claimService = new ClaimService();
            var result = claimService.ChooseExpense(userId, Id, Data);
            return Content(result.ToString());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  ClaimModel claimModel)
        {
            int userId = (int)Session["userId"];

            claimModel._UserId = userId;
            claimService = new ClaimService();


            if (ModelState.IsValid)
            {
                long Id = claimService.Add(claimModel);

                claimModel = claimService.GetById(userId, Id);
                if (claimModel != null)
                {
                    claimModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    claimModel = claimService.GetNewModel(userId);
                    claimModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  ClaimModel claimModel)
        {
            int userId = (int)Session["userId"];

            claimModel._UserId = (int)Session["userId"];
            claimService = new ClaimService();
            claimModel._FormMode = FormModeEnum.Edit;

            if (ModelState.IsValid)
            {
                claimService.Update(claimModel);
                claimModel = claimService.GetById(userId, claimModel.Id);
                if (claimModel != null)
                {
                    claimModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    claimModel = claimService.GetNewModel(userId);
                    claimModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimModel claimModel;

            claimService = new ClaimService();
            claimService.Post(userId, Id);

            claimModel = claimService.GetById(userId, Id);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                claimModel = claimService.GetNewModel(userId);
                claimModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            ClaimModel claimModel;

            claimService = new ClaimService();
            claimService.Cancel(userId, Id);

            claimModel = claimService.GetById(userId, Id);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                claimModel = claimService.GetNewModel(userId);
                claimModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            claimService = new ClaimService();
            var models = claimService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            claimService = new ClaimService();
            var models = claimService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }
        public ActionResult UpdateItem([ModelBinder(typeof(DevExpressEditorsBinder))] Claim_ExpenseModel model)
        {
            int userId = (int)Session["userId"];
            ClaimModel claimModel;
            model._UserId = userId;

            claimService = new ClaimService();
            claimService.UpdateExpenseDetail(userId, model);
            claimModel = claimService.GetById(userId, model.Id);
            if (claimModel != null)
            {
                claimModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                claimModel = claimService.GetNewModel(userId);
                claimModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, claimModel);
        }
    }
}