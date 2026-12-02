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

using Models.Transaction.AdvanceExpense;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceExpenseController : BaseController
    {

        string VIEW_TAB_EXPENSE = "Partial/AdvanceExpense_Form_TabExpense_List_Partial";

        public ActionResult TabExpenseListPartial()
        {
            int userId = (int)Session["userId"];
            
            advanceExpenseService = new AdvanceExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = advanceExpenseService.GetAdvanceExpense_Expense(Id);

            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabExpenseEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            advanceExpenseService = new AdvanceExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                AdvanceExpense_ExpenseModel model = new AdvanceExpense_ExpenseModel();
                model.DetId = detId;
                advanceExpenseService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = advanceExpenseService.GetAdvanceExpense_Expense(Id);
            return PartialView(VIEW_TAB_EXPENSE, modelList);
        }




    }
}