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

        string VIEW_TAB_ACTIVITY = "Partial/ClaimRequest_Form_TabActivity_List_Partial";

        public ActionResult TabActivityListPartial()
        {
            int userId = (int)Session["userId"];
            
            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = claimRequestService.GetClaimRequest_Activity(Id);

            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabActivityEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                ClaimRequest_ActivityModel model = new ClaimRequest_ActivityModel();
                model.DetId = detId;
                claimRequestService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = claimRequestService.GetClaimRequest_Activity(Id);
            return PartialView(VIEW_TAB_ACTIVITY, modelList);
        }




    }
}