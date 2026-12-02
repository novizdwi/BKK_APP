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

using Models.Transaction.SettlementRequest;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementRequestController : BaseController
    {

        string VIEW_TAB_EXPENSE = "Partial/SettlementRequest_Form_TabExpense_List_Partial";

        public ActionResult TabExpenseListPartial()
        {
            int userId = (int)Session["userId"];
            
            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementRequestService.GetSettlementRequest_Expense(Id);

            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabExpenseEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SettlementRequest_ExpenseModel model = new SettlementRequest_ExpenseModel();
                model.DetId = detId;
                settlementRequestService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = settlementRequestService.GetSettlementRequest_Expense(Id);
            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }




    }
}