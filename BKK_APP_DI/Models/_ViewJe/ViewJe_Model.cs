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

namespace Models._ViewJe
{

    #region Models
    public class ViewJeMasterModel
    {
        //[Required(ErrorMessage = "required")]
        public int? TransId { get; set; }

        //[Required(ErrorMessage = "required")]
        public string DocType { get; set; }

        //[Required(ErrorMessage = "required")]
        public string DocNo { get; set; }

        //[Required(ErrorMessage = "required")]
        public string JeNo { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Description { get; set; }

        //[Required(ErrorMessage = "required")]
        public string IsMultiCur { get; set; }

        public List<ViewJeDetailModel> Details_ { get; set; }
    }

    public class ViewJeDetailModel
    {

        //[Required(ErrorMessage = "required")]
        public int? LineId { get; set; }

        //[Required(ErrorMessage = "required")]
        public string AccountCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public string AccountName { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CurCode { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? DebitTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? CreditTc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? DebitLc { get; set; }

        //[Required(ErrorMessage = "required")]
        public decimal? CreditLc { get; set; }

        //[Required(ErrorMessage = "required")]
        public string Project { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CostCenter1 { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CostCenter2 { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CostCenter3 { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CostCenter4 { get; set; }

        //[Required(ErrorMessage = "required")]
        public string CostCenter5 { get; set; }

    }

    #endregion

    #region Services

    public static class ViewJeModel
    {
        public static List<ViewJeMasterModel> GetMasterList(string code, long id)
        {
            var sql = PetaPoco.Sql.Builder
                .Append(";EXEC [SpSysGetViewJe] @0, @1", code, id);
            List<ViewJeMasterModel> models;
            models = DbProvider.dbApp.FetchOneToMany<ViewJeMasterModel, ViewJeDetailModel>(x => x.TransId, sql);

            return models;

        }

    }
    #endregion

}