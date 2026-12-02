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

        string VIEW_TAB_ATTACHMENT = "Partial/SellOut_Form_TabAttachment_List_Partial";

        public ActionResult TabAttachmentListPartial()
        {
            int userId = (int)Session["userId"];

            sellOutService = new SellOutService();

            var Id = Convert.ToInt64(Request["cbId"]);

            var modelList = sellOutService.GetSellOut_Attachments(Id);

            return PartialView(VIEW_TAB_ATTACHMENT, modelList);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult TabAttachmentEditModesDeletePartial(long detId)
        {
            int userId = (int)Session["userId"];

            sellOutService = new SellOutService();

            var Id = Convert.ToInt64(Request["cbId"]);

            try
            {
                SellOut_AttachmentModel model = new SellOut_AttachmentModel();
                model = sellOutService.GetSellOut_AttachmentByKey(detId);
                if (model != null)
                {
                    if (sellOutService.Detail_Delete(model) != 0)
                    {
                        string strFilename = SellOutUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName);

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


            var modelList = sellOutService.GetSellOut_Attachments(Id);
            return PartialView(VIEW_TAB_ATTACHMENT, modelList);

        }
    }


}