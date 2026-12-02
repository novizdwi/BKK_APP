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

        string VIEW_TAB_REFERENCE = "Partial/ApprovalDecision_Form_TabApproval_List_Partial";

        public ActionResult TabApprovalListPartial()
        {
            int userId = (int)Session["userId"];

            approvalDecisionService = new ApprovalDecisionService();
            DateTime? dateTo = null;
            DateTime? dateFrom = null;
            if (!string.IsNullOrEmpty(Request["hidden_DateTo"]))
            {
                dateTo = DateTime.Parse(Request["hidden_DateTo"]);
            }

            if (!string.IsNullOrEmpty(Request["hidden_DateFrom"]))
            {
                dateFrom = DateTime.Parse(Request["hidden_DateFrom"]);
            }
             
            int? originator = int.Parse(Request["hidden_Originator"].ToString());


            var modelList = approvalDecisionService.Find(userId, dateFrom, dateTo, originator);

            return PartialView(VIEW_TAB_REFERENCE, modelList);
        }
    }
}