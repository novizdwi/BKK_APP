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
using System.Text;

namespace Controllers.Transaction.SellOut
{
    public partial class SellOutController : BaseController
    {

        string VIEW_DETAIL = "SellOut";
        string VIEW_FORM_PARTIAL = "Partial/SellOut_Form_Partial";
        string VIEW_LIST_PARTIAL = "Partial/SellOut_List_Partial";
        string VIEW_PANEL_LIST_PARTIAL = "Partial/SellOut_Panel_List_Partial";

        SellOutService sellOutService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0)
        {

            int userId = (int)Session["userId"];

            sellOutService = new SellOutService();
            SellOutModel SellOutModel;
            if (Id == 0)
            {
                SellOutModel = sellOutService.GetNewModel(userId);
                SellOutModel._FormMode = FormModeEnum.New;
            }
            else
            {
                sellOutService = new SellOutService();
                SellOutModel = sellOutService.GetById(userId,Id);
                if (SellOutModel != null)
                {
                    SellOutModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return View(VIEW_DETAIL, SellOutModel);
        }


        public ActionResult DetailPartial(long Id = 0)
        {
            int userId = (int)Session["userId"];


            SellOutModel SellOutModel;

            sellOutService = new SellOutService();

            if (Id == 0)
            {
                SellOutModel = sellOutService.GetNewModel(userId);
                SellOutModel._FormMode = FormModeEnum.New;
            }
            else
            {
                SellOutModel = sellOutService.GetById(userId, Id);
                if (SellOutModel != null)
                {
                    SellOutModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    throw new Exception("[VALIDATION]-Data not exists");
                }
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult Add([ModelBinder(typeof(DevExpressEditorsBinder))]  SellOutModel SellOutModel)
        {
            int userId = (int)Session["userId"];

            SellOutModel._UserId = userId;
            sellOutService = new SellOutService();


            if (ModelState.IsValid)
            {
                long Id = sellOutService.Add(SellOutModel);

                SellOutModel = sellOutService.GetById(userId, Id);
                if (SellOutModel != null)
                {
                    SellOutModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    SellOutModel = sellOutService.GetNewModel(userId);
                    SellOutModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }




        [HttpPost, ValidateInput(false)]
        public ActionResult Update([ModelBinder(typeof(DevExpressEditorsBinder))]  SellOutModel SellOutModel)
        {
            int userId = (int)Session["userId"];

            SellOutModel._UserId = (int)Session["userId"];
            sellOutService = new SellOutService();
            SellOutModel._FormMode = FormModeEnum.Edit;



            if (ModelState.IsValid)
            {
                sellOutService.Update(SellOutModel);
                SellOutModel = sellOutService.GetById(userId, SellOutModel.Id);
                if (SellOutModel != null)
                {
                    SellOutModel._FormMode = FormModeEnum.Edit;
                }
                else
                {
                    SellOutModel = sellOutService.GetNewModel(userId);
                    SellOutModel._FormMode = FormModeEnum.New;
                }
            }
            else
            {
                string message = GetErrorModel();

                throw new Exception(string.Format("[VALIDATION] {0}", message));
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Post(long Id)
        {
            int userId = (int)Session["userId"];

            SellOutModel SellOutModel;

            sellOutService = new SellOutService();
            sellOutService.Post(userId, Id);

            SellOutModel = sellOutService.GetById(userId, Id);
            if (SellOutModel != null)
            {
                SellOutModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SellOutModel = sellOutService.GetNewModel(userId);
                SellOutModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult Cancel(long Id)
        {
            int userId = (int)Session["userId"];

            SellOutModel SellOutModel;

            sellOutService = new SellOutService();
            sellOutService.Cancel(userId, Id);

            SellOutModel = sellOutService.GetById(userId, Id);
            if (SellOutModel != null)
            {
                SellOutModel._FormMode = FormModeEnum.Edit;
            }
            else
            {
                SellOutModel = sellOutService.GetNewModel(userId);
                SellOutModel._FormMode = FormModeEnum.New;
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }
        public ActionResult TemplateDownload(long Id = 0)
        {
            int userId = (int)Session["userId"];

            // Urutan kolom HARUS sama dengan indeks 0..19 yang dibaca proses import
            var headers = new[]
            {
                new { Field = "CustId",             Caption = "CustId" },
                new { Field = "CustName",           Caption = "CustName" },
                new { Field = "CustArea",           Caption = "CustArea" },
                new { Field = "CustTerritory",      Caption = "CustTerritory" },
                new { Field = "CustAddress",        Caption = "CustAddress" },
                new { Field = "CustGroup",          Caption = "CustGroup" },
                new { Field = "ChannelGrp",         Caption = "ChannelGrp" },
                new { Field = "CustDate",           Caption = "CustDate (dd-MM-yyyy)" },
                new { Field = "CustMonth",          Caption = "CustMonth" },
                new { Field = "CustYear",           Caption = "CustYear" },
                new { Field = "Branch",             Caption = "Branch" },
                new { Field = "ItemCode",           Caption = "ItemCode" },
                new { Field = "ItemName",           Caption = "ItemName" },
                new { Field = "SalesQty",           Caption = "SalesQty" },
                new { Field = "Uom",                Caption = "Uom" },
                new { Field = "SalesValGrossExPpn", Caption = "SalesValGrossExPpn" },
                new { Field = "SalesValGrossInPpn", Caption = "SalesValGrossInPpn" },
                new { Field = "Discount",           Caption = "Discount" },
                new { Field = "SalesNetExPpn",      Caption = "SalesNetExPpn" },
                new { Field = "SalesNetInPpn",      Caption = "SalesNetInPpn" }
            };

            var settings = new GridViewSettings();
            settings.Name = "gvSellOutTemplate";

            foreach (var h in headers)
            {
                var field = h.Field;
                var caption = h.Caption;
                settings.Columns.Add(col =>
                {
                    col.FieldName = field;
                    col.Caption = caption;
                });
            }

            // Data kosong, jadi file hanya berisi baris header
            return GridViewExtension.ExportToXlsx(settings, new List<SellOut_ItemModel>(), "Sell Out Template");
        }

    }
}