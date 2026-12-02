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

        string VIEW_TAB_EXPENSE = "Partial/Claim_Form_TabExpense_List_Partial";

        public ActionResult TabExpenseListPartial()
        {
            int userId = (int)Session["userId"];      
            
            claimService = new ClaimService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = claimService.GetClaim_Expense(Id);

            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }


    }
}