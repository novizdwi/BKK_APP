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

        string VIEW_DETAIL = "ReportNeraca";
        string VIEW_FORM_PARTIAL = "Partial/ReportNeraca_Form_Partial";



        ReportNeracaService reportNeracaService;

        public ActionResult Index()
        {
            return RedirectToAction("Detail");
        }

        public ActionResult Detail(long Id = 0)
        {
            int userId = (int)Session["userId"];

            reportNeracaService = new ReportNeracaService();
            ReportNeracaModel reportNeracaModel;
            reportNeracaModel = reportNeracaService.GetNewModel(userId);

            return View(VIEW_DETAIL, reportNeracaModel);
        }

        public ActionResult GetReport(DateTime date)
        {
            int userId = (int)Session["userId"];

            reportNeracaService = new ReportNeracaService();
            ReportNeracaModel reportNeracaModel;
            reportNeracaModel = reportNeracaService.GetReportModel(userId,date);

            return View(VIEW_DETAIL, reportNeracaModel);
        }



    }
}