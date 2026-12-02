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

using Models.Transaction.SettlementInventory;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementInventoryController : BaseController
    {

        string VIEW_TAB_INVENTORY = "Partial/SettlementInventory_Form_TabInventory_List_Partial";

        public ActionResult TabInventoryListPartial()
        {
            int userId = (int)Session["userId"];
            
            settlementInventoryService = new SettlementInventoryService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementInventoryService.GetSettlementInventory_Inventory(Id);

            return PartialView(VIEW_TAB_INVENTORY, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabInventoryEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            settlementInventoryService = new SettlementInventoryService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SettlementInventory_InventoryModel model = new SettlementInventory_InventoryModel();
                model.DetId = detId;
                settlementInventoryService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = settlementInventoryService.GetSettlementInventory_Inventory(Id);
            return PartialView(VIEW_TAB_INVENTORY, modelList);
        }




    }
}