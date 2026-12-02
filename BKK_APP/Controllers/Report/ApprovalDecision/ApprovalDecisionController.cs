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

using Models.Report.ApprovalDecision;
using Models._Utils;

namespace Controllers.Report
{
    public partial class ApprovalDecisionController : BaseController
    {
        string VIEW_DETAIL = "ApprovalDecision";
        string VIEW_FORM_PARTIAL = "Partial/ApprovalDecision_Form_Partial";
        string VIEW_FORM_APPROVAL_PARTIAL = "Partial/ApprovalDecision_Form_TabApproval_List_Partial";

        ApprovalDecisionService approvalDecisionService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }


        public ActionResult Detail()
        {
            int userId = (int)Session["userId"];

            approvalDecisionService = new ApprovalDecisionService();
            ApprovalDecisionModel approvalDecisionModel;

            approvalDecisionModel = approvalDecisionService.GetNewModel(userId);


            return View(VIEW_DETAIL, approvalDecisionModel);
        }

        public ActionResult DetailPartial()
        {
            int userId = (int)Session["userId"];

            ApprovalDecisionModel approvalDecisionModel;

            approvalDecisionService = new ApprovalDecisionService();
            approvalDecisionModel = approvalDecisionService.GetNewModel(userId);


            return PartialView(VIEW_FORM_PARTIAL, approvalDecisionModel);
        }


        public ActionResult Find(DateTime? DateFrom, DateTime? DateTo, int? Originator)
        {
            int userId = (int)Session["userId"];

            approvalDecisionService = new ApprovalDecisionService();
            var models = approvalDecisionService.Find(userId, DateFrom, DateTo, Originator);

            return PartialView(VIEW_FORM_APPROVAL_PARTIAL, models);
        }

        public ActionResult Update(ApprovalDecisionModel model, string action = "")
        {
            int userId = (int)Session["userId"];
            model._UserId = userId;

            approvalDecisionService = new ApprovalDecisionService();
            approvalDecisionService.Update(model, action);

            ApprovalDecisionModel approvalDecisionModel;
            approvalDecisionModel = approvalDecisionService.GetNewModel(userId);

            return PartialView(VIEW_FORM_PARTIAL, approvalDecisionModel);
        }

       

    }
}