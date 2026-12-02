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
using Models.Transaction.AdvanceRequest;
using Models._Utils;
using System.IO;

using Models._PetaPoco;


namespace Controllers.Transaction.Advance
{
    public partial class AdvanceRequestController : BaseController
    {
        string VIEW_ATTACHMENT_PANEL_PARTIAL = "Partial/Attachment/Attachment_Panel_Partial";

        string VIEW_ATTACHMENT_FORM_PARTIAL = "Partial/Attachment/Attachment_Form_Partial";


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



        [HttpPost, ValidateInput(false)]
        public ActionResult Attachment_Upload()
        {
            int userId = (int)Session["userId"];

            var Id = Request["Id"];

            var UploadMultiFile = UploadControlExtension.GetUploadedFiles("UploadMultiFile", AdvanceRequestUploadControlHelper.ValidationSettings, AdvanceRequestUploadControlHelper.FileUploadComplete);


            if (UploadMultiFile != null)
            {
                for (int i = 0; i < UploadMultiFile.Length; i++)
                {
                    if (!UploadMultiFile[i].IsValid)
                    {
                        return null;
                    }
                }

                advanceRequestService = new AdvanceRequestService();

                List<AdvanceRequest_AttachmentModel> listModel = new List<AdvanceRequest_AttachmentModel>();

                for (int i = 0; i < UploadMultiFile.Length; i++)
                {
                    if (UploadMultiFile[i].FileBytes.Length > 0 && UploadMultiFile[i].IsValid)
                    {

                        var guid = Guid.NewGuid().ToString();

                        AdvanceRequest_AttachmentModel model = new AdvanceRequest_AttachmentModel();
                        model.Id = long.Parse(Id);
                        model.FileName = UploadMultiFile[i].FileName;
                        model.Guid = guid;
                        model._UserId = (int)Session["userId"];
                        model.FileIndex_ = i;
                        listModel.Add(model);
                    }
                }

                advanceRequestService.Detail_Add(listModel);

                for (int i = 0; i < listModel.Count; i++)
                {
                    string strFilename = AdvanceRequestUploadControlHelper.GetFilePath(listModel[i].Guid + "_" + listModel[i].FileName);

                    UploadMultiFile[listModel[i].FileIndex_].SaveAs(strFilename);

                }

            }



            return null;
        }


        public FileResult Attachment_Download(int DetId = 0)
        {
            int userId = (int)Session["userId"];


            Tx_AdvanceRequest_Attachment model = DbProvider.dbApp.SingleOrDefault<Tx_AdvanceRequest_Attachment>((object)DetId);
            if (model != null)
            {
                string fileName = model.FileName;
                return File(AdvanceRequestUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName), System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            return null;

        }



    }



    public class AdvanceRequestUploadControlHelper
    {
        public const string UploadDirectory = "~/Content/Attachment/AdvanceRequest/";

        public static DevExpress.Web.ASPxUploadControl.ValidationSettings ValidationSettings = new DevExpress.Web.ASPxUploadControl.ValidationSettings()
        {
            AllowedFileExtensions = new string[] { ".xls", ".xlsx", ".doc", ".docx", ".pdf", ".txt", ".csv", ".jpg", ".jpeg", ".jpe", ".gif", ".png", ".msg" },
            MaxFileSize = 2097152
        };

        public static string GetFilePath(string FileName)
        {
            var resultFilePath = UploadDirectory + FileName;
            return HttpContext.Current.Request.MapPath(resultFilePath);
        }

        public static void FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                e.CallbackData = "mantap";
            }
            else
            {
                e.CallbackData = "";
            }

        }
    }


}