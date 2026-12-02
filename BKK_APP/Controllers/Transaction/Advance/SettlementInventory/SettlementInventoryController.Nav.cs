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

using Models.Transaction.SettlementInventory;
using Models._Utils;

namespace Controllers.Transaction.Advance
{
    public partial class SettlementInventoryController : BaseController
    {

        [HttpPost, ValidateInput(false)]
        public ActionResult NavFirst()
        {
            int userId = (int)Session["userId"];

            SettlementInventoryModel settlementInventoryModel;
            settlementInventoryService = new SettlementInventoryService();

            settlementInventoryModel = settlementInventoryService.NavFirst(userId);
            if (settlementInventoryModel != null)
            {
                settlementInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementInventoryModel == null)
            {
                //settlementInventoryModel = settlementInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavPrevious(long Id = 0)
        {
            int userId = (int)Session["userId"];


            SettlementInventoryModel settlementInventoryModel;
            settlementInventoryService = new SettlementInventoryService();

            settlementInventoryModel = settlementInventoryService.NavPrevious(userId, Id);
            if (settlementInventoryModel != null)
            {
                settlementInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementInventoryModel == null)
            {
                //settlementInventoryModel = settlementInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult NavNext(long Id = 0)
        {
            int userId = (int)Session["userId"];



            SettlementInventoryModel settlementInventoryModel;
            settlementInventoryService = new SettlementInventoryService();

            settlementInventoryModel = settlementInventoryService.NavNext(userId, Id);
            if (settlementInventoryModel != null)
            {

                settlementInventoryModel._FormMode = FormModeEnum.Edit;

            }

            if (settlementInventoryModel == null)
            {
                //settlementInventoryModel = settlementInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult NavLast()
        {
            int userId = (int)Session["userId"];

            SettlementInventoryModel settlementInventoryModel;
            settlementInventoryService = new SettlementInventoryService();

            settlementInventoryModel = settlementInventoryService.NavLast(userId);
            if (settlementInventoryModel != null)
            {
                settlementInventoryModel._FormMode = FormModeEnum.Edit;
            }

            if (settlementInventoryModel == null)
            {
                //settlementInventoryModel = settlementInventoryService.GetNewModel(); 
                throw new Exception("[VALIDATION]-Data not exists");
            }

            return PartialView(VIEW_FORM_PARTIAL, settlementInventoryModel);
        }



    }
}