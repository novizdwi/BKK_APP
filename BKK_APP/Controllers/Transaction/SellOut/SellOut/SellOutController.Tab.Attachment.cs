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
using Models.Transaction.SellOut;
using Models._Utils;
using System.IO;

using Models._PetaPoco;


namespace Controllers.Transaction.SellOut
{
    public partial class SellOutController : BaseController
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

            var UploadMultiFile = UploadControlExtension.GetUploadedFiles("UploadMultiFile", SellOutUploadControlHelper.ValidationSettings, SellOutUploadControlHelper.FileUploadComplete);


            if (UploadMultiFile != null)
            {
                for (int i = 0; i < UploadMultiFile.Length; i++)
                {
                    if (!UploadMultiFile[i].IsValid)
                    {
                        return null;
                    }
                }

                // Pastikan folder tujuan ada; kalau belum, dibuat (termasuk folder induknya)
                string uploadFolder = Path.GetDirectoryName(SellOutUploadControlHelper.GetFilePath("dummy"));
                Directory.CreateDirectory(uploadFolder);

                sellOutService = new SellOutService();

                List<SellOut_AttachmentModel> listModel = new List<SellOut_AttachmentModel>();

                for (int i = 0; i < UploadMultiFile.Length; i++)
                {
                    if (UploadMultiFile[i].FileBytes.Length > 0 && UploadMultiFile[i].IsValid)
                    {

                        var guid = Guid.NewGuid().ToString();

                        SellOut_AttachmentModel model = new SellOut_AttachmentModel();
                        model.Id = long.Parse(Id);
                        model.FileName = UploadMultiFile[i].FileName;
                        model.Guid = guid;
                        model._UserId = (int)Session["userId"];
                        model.FileIndex_ = i;
                        listModel.Add(model);
                    }
                }

                sellOutService.Detail_Add(listModel);

                for (int i = 0; i < listModel.Count; i++)
                {
                    string strFilename = SellOutUploadControlHelper.GetFilePath(listModel[i].Guid + "_" + listModel[i].FileName);

                    UploadMultiFile[listModel[i].FileIndex_].SaveAs(strFilename);

                }

            }

            return null;
        }


        public FileResult Attachment_Download(int DetId = 0)
        {
            int userId = (int)Session["userId"];


            Tx_SellOut_Attachment model = DbProvider.dbApp.SingleOrDefault<Tx_SellOut_Attachment>((object)DetId);
            if (model != null)
            {
                string fileName = model.FileName;
                return File(SellOutUploadControlHelper.GetFilePath(model.Guid + "_" + model.FileName), System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            return null;

        }



    }



    public class SellOutUploadControlHelper
    {
        public const string UploadDirectory = "~/Content/Attachment/SellOut/";

        public static DevExpress.Web.ASPxUploadControl.ValidationSettings ValidationSettings = new DevExpress.Web.ASPxUploadControl.ValidationSettings()
        {
            AllowedFileExtensions = new string[] { ".xlsx" },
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