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

using Models.Report.ApprovalStatus;
using Models._Utils;

namespace Controllers.Report
{
    public partial class ApprovalStatusController : BaseController
    {
        string VIEW_DETAIL = "ApprovalStatus";
        string VIEW_FORM_PARTIAL = "Partial/ApprovalStatus_Form_Partial";
        string VIEW_FORM_APPROVAL_PARTIAL = "Partial/ApprovalStatus_Form_TabApproval_List_Partial";


        string VIEW_DETAIL_LIST_PARTIAL = "Partial/DetailStatus_List_Partial";
        string VIEW_DETAIL_PANEL_LIST_PARTIAL = "Partial/DetailStatus_Panel_List_Partial";

        ApprovalStatusService approvalStatusService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }


        public ActionResult Detail()
        {
            int userId = (int)Session["userId"];

            approvalStatusService = new ApprovalStatusService();
            ApprovalStatusModel approvalStatusModel;

            approvalStatusModel = approvalStatusService.GetNewModel(userId);


            return View(VIEW_DETAIL, approvalStatusModel);
        }

        public ActionResult DetailPartial()
        {
            int userId = (int)Session["userId"];

            ApprovalStatusModel approvalStatusModel;

            approvalStatusService = new ApprovalStatusService();
            approvalStatusModel = approvalStatusService.GetNewModel(userId);


            return PartialView(VIEW_FORM_PARTIAL, approvalStatusModel);
        }


        public ActionResult Find(DateTime? DateFrom, DateTime? DateTo, int? Originator, string Status, string ObjectCode)
        {
            int userId = (int)Session["userId"];

            approvalStatusService = new ApprovalStatusService();
            var models = approvalStatusService.Find(userId, DateFrom, DateTo, Originator, Status, ObjectCode);

            return PartialView(VIEW_FORM_APPROVAL_PARTIAL, models);
        }

        //-------------------------
        //GetDetail
        //-------------------------
        public ActionResult DetailStatus_ListPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            approvalStatusService = new ApprovalStatusService();
            var models = approvalStatusService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_LIST_PARTIAL, models);
        }

        public ActionResult DetailStatus_PopupListLoadOnDemandPartial()
        {
            int userId = (int)Session["userId"];
            int apprId = int.Parse(Request["hidden_ApprId"]);

            approvalStatusService = new ApprovalStatusService();
            var models = approvalStatusService.GetDetail(userId, apprId);

            return PartialView(VIEW_DETAIL_PANEL_LIST_PARTIAL, models);
        }


    }
}