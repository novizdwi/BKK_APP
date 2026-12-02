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

        string VIEW_TAB_ACTIVITY = "Partial/SettlementRequest_Form_TabActivity_List_Partial";

        public ActionResult TabActivityListPartial()
        {
            int userId = (int)Session["userId"];
            
            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementRequestService.GetSettlementRequest_Activity(Id);

            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabActivityEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SettlementRequest_ActivityModel model = new SettlementRequest_ActivityModel();
                model.DetId = detId;
                settlementRequestService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = settlementRequestService.GetSettlementRequest_Activity(Id);
            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }




    }
}