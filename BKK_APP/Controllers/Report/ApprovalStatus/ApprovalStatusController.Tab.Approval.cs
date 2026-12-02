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

        string VIEW_TAB_REFERENCE = "Partial/ApprovalStatus_Form_TabApproval_List_Partial";

        public ActionResult TabApprovalListPartial()
        {
            int userId = (int)Session["userId"];

            approvalStatusService = new ApprovalStatusService();

            DateTime? dateTo = DateTime.Parse(Request["hidden_DateTo"]);
            DateTime? dateFrom = DateTime.Parse(Request["hidden_DateFrom"]);
            string resultStatus = (Request["hidden_ResultStatus"]).ToString();
            int? originator = int.Parse(Request["hidden_Originator"]);
            string objectCode = (Request["hidden_ObjectCode"]).ToString();


            var modelList = approvalStatusService.Find(userId, dateFrom, dateTo, originator, resultStatus, objectCode);

            return PartialView(VIEW_TAB_REFERENCE, modelList);
        }
    }
}