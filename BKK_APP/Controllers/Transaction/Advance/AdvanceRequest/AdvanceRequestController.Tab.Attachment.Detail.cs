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

        string VIEW_TAB_ATTACHMENT = "Partial/AdvanceRequest_Form_TabAttachment_List_Partial";

        public ActionResult TabAttachmentListPartial()
        {
            int userId = (int)Session["userId"];

            advanceRequestService = new AdvanceRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = advanceRequestService.GetAdvanceRequest_Attachments(Id);

            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult TabAttachmentEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            advanceRequestService = new AdvanceRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);



            try
            {
                AdvanceRequest_AttachmentModel model = new AdvanceRequest_AttachmentModel();
                model = advanceRequestService.GetAdvanceRequest_AttachmentByKey(detId);
                if (model != null)
                {
                    if (advanceRequestService.Detail_Delete(model) != 0)
                    {
                        string strFilename = AdvanceRequestUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName);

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


            var modelList = advanceRequestService.GetAdvanceRequest_Attachments(Id);
            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }
    }


}