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

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            SellOutModel SellOutModel;
            sellOutService = new SellOutService();

            SellOutModel = sellOutService.NavFirst(userId);
            if (SellOutModel != null)
            {
                SellOutModel._FormMode = FormModeEnum.Edit;
            }

            if (SellOutModel == null)
            {
                //SellOutModel = SellOutService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            SellOutModel SellOutModel;
            sellOutService = new SellOutService();

            SellOutModel = sellOutService.NavPrevious(userId, Id);
            if (SellOutModel != null)
            {
                SellOutModel._FormMode = FormModeEnum.Edit;
            }

            if (SellOutModel == null)
            {
                //SellOutModel = SellOutService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            SellOutModel SellOutModel;
            sellOutService = new SellOutService();

            SellOutModel = sellOutService.NavNext(userId, Id);
            if (SellOutModel != null)
            {

                SellOutModel._FormMode = FormModeEnum.Edit;

            }

            if (SellOutModel == null)
            {
                //SellOutModel = SellOutService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            SellOutModel SellOutModel;
            sellOutService = new SellOutService();

            SellOutModel = sellOutService.NavLast(userId);
            if (SellOutModel != null)
            {
                SellOutModel._FormMode = FormModeEnum.Edit;
            }

            if (SellOutModel == null)
            {
                //SellOutModel = SellOutService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, SellOutModel);
        }



    }
}