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

namespace Controllers.Transaction.Claim
{
    public partial class ClaimController : BaseController
    {

        string VIEW_TAB_ACTIVITY = "Partial/UpdateItem/UpdateItem_TabActivity_List_Partial";

        public ActionResult TabActivityListPartial()
        {
            int userId = (int)Session["userId"];
            
            claimService = new ClaimService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = claimService.GetClaim_Activity(Id);

            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }
    }
}