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

using Models.Transaction.SellOut;
using Models._Utils;

namespace Controllers.Transaction.SellOut
{
    public partial class SellOutController : BaseController
    {

        string VIEW_TAB_ITEM = "Partial/SellOut_Form_TabItem_List_Partial";

        public ActionResult TabItemListPartial()
        {
            int userId = (int)Session["userId"];
            
            sellOutService = new SellOutService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = sellOutService.GetSellOut_Item(Id);

            return PartialView(VIEW_TAB_ITEM, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabItemEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            sellOutService = new SellOutService();

            var Id = Convert.ToInt64(Request["cbId"]); 
            try
            {


                SellOut_ItemModel model = new SellOut_ItemModel();
                model.DetId = detId;
                sellOutService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = sellOutService.GetSellOut_Item(Id);
            return PartialView(VIEW_TAB_ITEM, modelList);
        }




    }
}