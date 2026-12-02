using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using PetaPoco;
using System.Transactions;
using Models._Utils;
using Models._PetaPoco;
using Models.Api;
using Models._Sap;
using SAPbobsCOM;
using System.Configuration;

namespace Models.Report.ReportNeraca
{

    #region Models

    public class ReportNeracaModel
    {
        //public bool IsIncludeExpired { get; set; }

        public DateTime? FilterDate { get; set; }
        public DateTime? FilterYear { get; set; }

        public List<ReportNeraca_AktivaModel> ListAktivas_ = new List<ReportNeraca_AktivaModel>();
        public List<ReportNeraca_PasivaModel> ListPasivas_ = new List<ReportNeraca_PasivaModel>();
    }

    public class ReportNeraca_AktivaModel
    {
        public DateTime DocDate { get; set; }
        public string AccountParent { get; set; }
        public string AccountParentCode { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public decimal Amount { get; set; }
        public string AccountType { get; set; }

    }

    public class ReportNeraca_PasivaModel
    {
        public DateTime DocDate { get; set; }
        public string AccountParent { get; set; }
        public string AccountParentCode { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public decimal Amount { get; set; }
        public string AccountType { get; set; }

    }

    #endregion

    #region Services

    public class ReportNeracaService
    {
        public ReportNeracaModel GetNewModel(int userId = -1)
        {
            ReportNeracaModel model = new ReportNeracaModel();

            return model;
        }

        public ReportNeracaModel GetReportModel(int userId = -1, DateTime? date=null)
        {
            ReportNeracaModel model = new ReportNeracaModel();

            model.FilterDate= date;
            model.ListAktivas_ = GetAktivas(date);
            model.ListPasivas_ = GetPasivas(date);

            return model;
        }

        public List<ReportNeraca_AktivaModel> GetAktivas(DateTime? filterDate)
        {
            var sql = PetaPoco.Sql.Builder
                      .Append(";EXEC [_IDU_Neraca] @FilterDate ",
                      new
                      {
                          FilterDate = filterDate.ToString()
                      }
                    );
            var listModel = DbProvider.dbApp.Fetch<ReportNeraca_AktivaModel>(sql);

            var listAktivas = listModel.Where(x => x.AccountType == "AKTIVA").ToList();

            return listAktivas;
        }

        public List<ReportNeraca_PasivaModel> GetPasivas(DateTime? filterDate)
        {
            var sql = PetaPoco.Sql.Builder
                      .Append(";EXEC [_IDU_Neraca] @FilterDate ",
                      new
                      {
                          FilterDate = filterDate.ToString()
                      }
                    );
            var listModel = DbProvider.dbApp.Fetch<ReportNeraca_PasivaModel>(sql);

            var listPasivas = listModel.Where(x => x.AccountType == "PASIVA").ToList();

            return listPasivas;
        }

    }




    #endregion

}