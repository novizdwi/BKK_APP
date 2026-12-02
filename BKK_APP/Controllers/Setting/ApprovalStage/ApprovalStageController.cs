using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web.Mvc;
using System.IO;
using System.Threading;
using PetaPoco;

using DevExpress.Web.ASPxUploadControl;

using System.Net;

using Models;
using Models.Setting.ApprovalStage;

namespace Controllers.Setting
{
    public partial class ApprovalStageController : BaseController
    {

        string VIEW_DETAIL = "ApprovalStage";
        string VIEW_FORM_PARTIAL = "Partial/ApprovalStage_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/ApprovalStage_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/ApprovalStage_Panel_List_Partial";

        ApprovalStageService approvalStageService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }


        public ActionResult Detail(int Id = 0)
        {

            approvalStageService = new ApprovalStageService();
            ApprovalStageModel approvalStageModel;
            if (Id == 0)
            {

                approvalStageModel = approvalStageService.GetNewModel();
                approvalStageModel._FormMode = FormModeEnum.New;
            }
            else
            {
                approvalStageService = new ApprovalStageService();
                approvalStageModel = approvalStageService.GetById(Id);
                if (approvalStageModel != null)
                {
                    approvalStageModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data does not exist");
                }
            }

            return View(VIEW_DETAIL, approvalStageModel);
        }


        public ActionResult DetailPartial(int Id = 0)
        {

            ApprovalStageModel approvalStageModel;

            approvalStageService = new ApprovalStageService();

            if (Id == 0)
            {
                approvalStageModel = approvalStageService.GetNewModel();
                approvalStageModel._FormMode = FormModeEnum.New;
            }
            else
            {
                approvalStageModel = approvalStageService.GetById(Id);
                if (approvalStageModel != null)
                {
                    approvalStageModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data does not exist");
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, approvalStageModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  ApprovalStageModel approvalStageModel)
        {

            approvalStageModel._UserId = (int)Session["userId"];


            approvalStageService = new ApprovalStageService();


            if (ModelState.IsValid)
            {
                approvalStageService.Add(approvalStageModel);
                approvalStageModel = approvalStageService.GetNewModel();
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }


            approvalStageModel._FormMode = Models.FormModeEnum.New;

            return PartialView(VIEW_FORM_PARTIAL, approvalStageModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  ApprovalStageModel approvalStageModel)
        {

            approvalStageModel._UserId = (int)Session["userId"];

            approvalStageService = new ApprovalStageService();
            approvalStageModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                approvalStageService.Update(approvalStageModel);
                approvalStageModel = approvalStageService.GetById(approvalStageModel.Id);
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, approvalStageModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Delete(int Id = 0)
        {

            approvalStageService = new ApprovalStageService();

            if (Id != 0)
            {
                approvalStageService = new ApprovalStageService();
                approvalStageService.DeleteById((int)Session["userId"], Id);

            }

            ApprovalStageModel approvalStageModel = new ApprovalStageModel();
            return PartialView(VIEW_FORM_PARTIAL, approvalStageModel);
        }




    }



}