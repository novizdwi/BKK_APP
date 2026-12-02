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


        public FileResult TemplateDownload(long Id = 0)
        {
            int userId = (int)Session["userId"];

            // Isi CSV (template/header)
            var csv = new StringBuilder();
            csv.AppendLine("TransDate (dd/mm/yyyy); FromWarehouse; ToWarehouse; Remarks");
            csv.AppendLine(";;;;");
            csv.AppendLine("ItemCode; Quantity; FreeText");
            csv.AppendLine(";;;");

            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(csv.ToString());

            return File(buffer, "text/csv", "Sell Out Template.csv");
        }


    }
}