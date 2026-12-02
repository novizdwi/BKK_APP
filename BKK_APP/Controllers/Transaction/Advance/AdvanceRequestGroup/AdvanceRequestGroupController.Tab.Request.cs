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

using Models.Transaction.AdvanceRequestGroup;
using Models._Utils;
using Models.Transaction.AdvanceRequest;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceRequestGroupController : BaseController
    {

        string VIEW_TAB_REQUEST = "Partial/AdvanceRequestGroup_Form_TabRequest_List_Partial";

        public ActionResult TabRequestListPartial()
        {
            int userId = (int)Session["userId"];
            
            advanceRequestGroupService = new AdvanceRequestGroupService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = advanceRequestGroupService.GetAdvanceRequestGroup_Request(Id);

            return PartialView(VIEW_TAB_REQUEST, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabRequestEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            advanceRequestGroupService = new AdvanceRequestGroupService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                AdvanceRequestGroup_RequestModel model = new AdvanceRequestGroup_RequestModel();
                model.DetId = detId;
                advanceRequestGroupService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = advanceRequestGroupService.GetAdvanceRequestGroup_Request(Id);
            return PartialView(VIEW_TAB_REQUEST, modelList);
        }

        public ContentResult ChooseRequest(long Id, String[] Data)
        {
            int userId = (int)Session["userId"];

            advanceRequestGroupService = new AdvanceRequestGroupService();
            var result = advanceRequestGroupService.ChooseRequest(userId, Id, Data);


            return Content(result.ToString());
        }


    }
}