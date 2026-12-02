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

using Models.Transaction.AdvanceRequest;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceRequestController : BaseController
    {

        string VIEW_TAB_ACTIVITY = "Partial/AdvanceRequest_Form_TabActivity_List_Partial";

        public ActionResult TabActivityListPartial()
        {
            int userId = (int)Session["userId"];
            
            advanceRequestService = new AdvanceRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = advanceRequestService.GetAdvanceRequest_Activity(Id);

            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabActivityEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            advanceRequestService = new AdvanceRequestService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                AdvanceRequest_ActivityModel model = new AdvanceRequest_ActivityModel();
                model.DetId = detId;
                advanceRequestService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = advanceRequestService.GetAdvanceRequest_Activity(Id);
            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }




    }
}