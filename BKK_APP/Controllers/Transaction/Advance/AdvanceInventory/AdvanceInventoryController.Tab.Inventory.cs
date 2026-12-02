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

using Models.Transaction.AdvanceInventory;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class AdvanceInventoryController : BaseController
    {

        string VIEW_TAB_INVENTORY = "Partial/AdvanceInventory_Form_TabInventory_List_Partial";

        public ActionResult TabInventoryListPartial()
        {
            int userId = (int)Session["userId"];
            
            advanceInventoryService = new AdvanceInventoryService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = advanceInventoryService.GetAdvanceInventory_Inventory(Id);

            return PartialView(VIEW_TAB_INVENTORY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabInventoryEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            advanceInventoryService = new AdvanceInventoryService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                AdvanceInventory_InventoryModel model = new AdvanceInventory_InventoryModel();
                model.DetId = detId;
                advanceInventoryService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = advanceInventoryService.GetAdvanceInventory_Inventory(Id);
            return PartialView(VIEW_TAB_INVENTORY, modelList);
        }




    }
}