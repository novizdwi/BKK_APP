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
using DevExpress.Web.ASPxUploadControl;
using Models._Utils;
using System.IO;

using Models._PetaPoco;
using Models.Transaction.SettlementRequest;
using Models.Transaction.SettlementInventory;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementInventoryController : BaseController
    {
        string VIEW_ATTACHMENT_PANEL_PARTIAL = "Partial/Attachment/Attachment_Panel_Partial";

        string VIEW_ATTACHMENT_FORM_PARTIAL = "Partial/Attachment/Attachment_Form_Partial";

        string VIEW_TAB_ATTACHMENT = "Partial/SettlementInventory_Form_TabAttachment_List_Partial";


        public ActionResult TabAttachmentListPartial()
        {
            int userId = (int)Session["userId"];

            settlementInventoryService = new SettlementInventoryService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementInventoryService.GetSettlementRequest_Attachments(Id);

            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }
        public ActionResult Attachment_PopupListLoadOnDemandPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];


            ViewBag.Id = Id;
            return PartialView(VIEW_ATTACHMENT_PANEL_PARTIAL);
        }

        public ActionResult Attachment_DetailPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];

            ViewBag.Id = Id;
            return PartialView(VIEW_ATTACHMENT_FORM_PARTIAL);
        }


    }

}