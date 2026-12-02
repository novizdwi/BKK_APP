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

        string VIEW_TAB_ACTIVITY = "Partial/SettlementExpense_Form_TabActivity_List_Partial";

        public ActionResult TabActivityListPartial()
        {
            int userId = (int)Session["userId"];
            
            settlementExpenseService = new SettlementExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementExpenseService.GetSettlementExpense_Activity(Id);

            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabActivityEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            settlementExpenseService = new SettlementExpenseService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SettlementExpense_ActivityModel model = new SettlementExpense_ActivityModel();
                model.DetId = detId;
                settlementExpenseService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = settlementExpenseService.GetSettlementExpense_Activity(Id);
            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }




    }
}