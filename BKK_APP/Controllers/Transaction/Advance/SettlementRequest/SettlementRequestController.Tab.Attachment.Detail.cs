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

        string VIEW_TAB_ATTACHMENT = "Partial/SettlementRequest_Form_TabAttachment_List_Partial";

        public ActionResult TabAttachmentListPartial()
        {
            int userId = (int)Session["userId"];

            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = settlementRequestService.GetSettlementRequest_Attachments(Id);

            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult TabAttachmentEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            settlementRequestService = new SettlementRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);



            try
            {
                SettlementRequest_AttachmentModel model = new SettlementRequest_AttachmentModel();
                model = settlementRequestService.GetSettlementRequest_AttachmentByKey(detId);
                if (model != null)
                {
                    if (settlementRequestService.Detail_Delete(model) != 0)
                    {
                        string strFilename = SettlementRequestUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName);

                        if (System.IO.File.Exists(strFilename))
                        {
                            System.IO.File.Delete(strFilename);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDesc = ex.Message;
            }


            var modelList = settlementRequestService.GetSettlementRequest_Attachments(Id);
            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }
    }


}