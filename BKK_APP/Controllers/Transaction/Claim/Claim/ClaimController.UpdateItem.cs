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
        string VIEW_UPDATEITEM_PANEL_PARTIAL = "Partial/UpdateItem/UpdateItem_Panel_Partial";
        
        string VIEW_UPDATEITEM_FORM_PARTIAL = "Partial/UpdateItem/UpdateItem_Form_Partial";
        public ActionResult UpdateItem_PopupListOnDemandPartial(long Id = 0, long ClaimExpenseId = 0, bool ReadOnly = false)
        {
            int userId = (int)Session["userId"];
            ViewBag.Id = Id;
            ViewBag.ReadOnly = ReadOnly;
            claimService = new ClaimService();
            Claim_ExpenseModel model;

            if (Id != 0 && ClaimExpenseId != 0)
            {
                model = claimService.UpdateItem_GetById(userId, ClaimExpenseId);
            }
            else
            {
                model = null;
            }

            return PartialView(VIEW_UPDATEITEM_PANEL_PARTIAL, model);
        }
    }
}