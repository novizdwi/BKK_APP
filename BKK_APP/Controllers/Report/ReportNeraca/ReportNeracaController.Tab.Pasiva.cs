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

using Models.Report.ReportNeraca;
using Models._Utils;

namespace Controllers.Report
{
    public partial class ReportNeracaController : BaseController
    {

        string VIEW_TAB_PASIVA = "Partial/ReportNeraca_Form_TabPasiva_List_Partial";

        public ActionResult TabPasivaListPartial()
        {
            int userId = (int)Session["userId"];

            reportNeracaService = new ReportNeracaService();

            DateTime? filterDate = null;
            if (!string.IsNullOrEmpty(Request["hidden_FilterDate"]))
            {
                filterDate = DateTime.Parse(Request["hidden_FilterDate"]);
            }

            var modelList = reportNeracaService.GetPasivas(filterDate);

            return PartialView(VIEW_TAB_PASIVA, modelList);
        }
    }
}