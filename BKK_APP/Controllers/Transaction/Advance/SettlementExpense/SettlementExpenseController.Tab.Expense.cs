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

using Models.Transaction.SettlementExpense;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementExpenseController : BaseController
    {

        string VIEW_TAB_EXPENSE = "Partial/SettlementExpense_Form_TabExpense_List_Partial";

        public ActionResult TabExpenseListPartial()
        {
            int userId = (int)Session["userId"];
            
            settlementExpenseService = new SettlementExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementExpenseService.GetSettlementExpense_Expense(Id);

            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabExpenseEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            settlementExpenseService = new SettlementExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SettlementExpense_ExpenseModel model = new SettlementExpense_ExpenseModel();
                model.DetId = detId;
                settlementExpenseService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = settlementExpenseService.GetSettlementExpense_Expense(Id);
            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }




    }
}