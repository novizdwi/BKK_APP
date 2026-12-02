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

using Models.Master.SellOutItem;
using Models._Utils;

namespace Controllers.Master
{
    public partial class SellOutItemController : BaseController
    {

        string VIEW_TAB_ITEM = "Partial/SellOutItem_Form_TabItem_List_Partial";

        public ActionResult TabItemListPartial()
        {
            int userId = (int)Session["userId"];
            
            sellOutItemService = new SellOutItemService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = sellOutItemService.GetSellOutItem_Detail(Id);

            return PartialView(VIEW_TAB_ITEM, modelList);
        }

 


        [HttpPost, ValidateInput(false)]
        public ActionResult TabItemEditModesDeletePartial(int detId)
        {
            int userId = (int)Session["userId"];

            //hotelArInvoiceService = new HotelArInvoiceService();

            sellOutItemService = new SellOutItemService();

            var Id = long.Parse(Request["cbId"]);
            try
            {


                SellOutItem_DetailModel model = new SellOutItem_DetailModel();
                model.DetId = detId;
                sellOutItemService.Detail_Delete(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }

            var modelList = sellOutItemService.GetSellOutItem_Detail(Id);
            return PartialView(VIEW_TAB_ITEM, modelList);
        }




    }
}