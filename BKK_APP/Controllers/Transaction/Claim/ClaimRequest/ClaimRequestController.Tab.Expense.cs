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

using Models.Transaction.ClaimRequest;
using Models._Utils;

namespace Controllers.Transaction.Claim
{
    public partial class ClaimRequestController : BaseController
    {

        string VIEW_TAB_EXPENSE = "Partial/ClaimRequest_Form_TabExpense_List_Partial";

        public ActionResult TabExpenseListPartial()
        {
            int userId = (int)Session["userId"];
            
            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = claimRequestService.GetClaimRequest_Expense(Id);

            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabExpenseEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                ClaimRequest_ExpenseModel model = new ClaimRequest_ExpenseModel();
                model.DetId = detId;
                claimRequestService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = claimRequestService.GetClaimRequest_Expense(Id);
            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }




    }
}