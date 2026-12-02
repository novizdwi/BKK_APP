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

        string VIEW_TAB_ATTACHMENT = "Partial/ClaimRequest_Form_TabAttachment_List_Partial";

        public ActionResult TabAttachmentListPartial()
        {
            int userId = (int)Session["userId"];

            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = claimRequestService.GetClaimRequest_Attachments(Id);

            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult TabAttachmentEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            claimRequestService = new ClaimRequestService();

            var Id = Convert.ToInt64(Request["cbId"]);



            try
            {
                ClaimRequest_AttachmentModel model = new ClaimRequest_AttachmentModel();
                model = claimRequestService.GetClaimRequest_AttachmentByKey(detId);
                if (model != null)
                {
                    if (claimRequestService.Detail_Delete(model) != 0)
                    {
                        string strFilename = ClaimRequestUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName);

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


            var modelList = claimRequestService.GetClaimRequest_Attachments(Id);
            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }
    }


}