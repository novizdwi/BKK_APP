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
using Models.Transaction.ClaimRequest;
using Models.Transaction.Claim;

namespace Controllers.Transaction.Claim
{
    public partial class ClaimController : BaseController
    {
        string VIEW_ATTACHMENT_PANEL_PARTIAL = "Partial/UpdateItem/Attachment_Panel_Partial";

        string VIEW_ATTACHMENT_FORM_PARTIAL = "Partial/UpdateItem/Attachment_Form_Partial";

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