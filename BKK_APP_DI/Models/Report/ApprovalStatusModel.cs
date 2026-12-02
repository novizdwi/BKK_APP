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
using Models._CrystalReport;

namespace Models.Report.ApprovalStatus
{

    #region Models
    public class ApprovalStatusModel
    {

        public int _UserId { get; set; }

        public int Id { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? Originator { get; set; }
        public string Status { get; set; }
        public string ObjectCode { get; set; }

        public List<ApprovalStatus_ApprovalModel> ListApprovals_ = new List<ApprovalStatus_ApprovalModel>();

    }

    public class ApprovalStatus_ApprovalModel
    {
        public long? ApprId { get; set; }
        public string TransType { get; set; }
        public string TransId { get; set; }
        public string TransName { get; set; }
        public string TransNo { get; set; }
        public DateTime? TransDate { get; set; }
        public string Originator { get; set; }
        public string TemplateName { get; set; }
        public string StageName { get; set; }

        public int? QtyApproved { get; set; }
        public string DocStatus { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Currency { get; set; }
        public decimal? AmountLc { get; set; }
    }


    public class ApprovalStatus_DetailStatusModel
    {
        public int? ApprDetId { get; set; }
        public string Step { get; set; }
        public string StageName { get; set; }
        public string Decision { get; set; }
        public string Approver { get; set; }
        public string Remarks { get; set; }
        public DateTime? DecisionTime { get; set; }
    }


    #endregion

    #region Services

    public class ApprovalStatusService
    {
        public ApprovalStatusModel GetNewModel(int userId)
        {
            ApprovalStatusModel model = new ApprovalStatusModel();
            model.Originator = -1;
            model.DateFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); //DateTime.Today.AddMonths(-1);
            model.DateTo = DateTime.Now;
            model.Status = "Waiting";

            return model;
        }

        public List<ApprovalStatus_ApprovalModel> Find(int UserId, DateTime? DateFrom, DateTime? DateTo, int? Originator, string Status, string ObjectCode)
        {
            var formAuthorizeSqlWhere = GeneralGetList.GetFormTransAuthorizeSqlWhere(UserId, "ApprovalStatus", "T0");
            string where = formAuthorizeSqlWhere.ToString();

            string ssql = ";EXEC SpApprovalStatus_GetApproval @0,@1,@2,@3,@4,@5,@6 ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_ApprovalModel>(ssql, UserId, DateFrom, DateTo, Originator, Status, ObjectCode, where);
        }

        public List<ApprovalStatus_DetailStatusModel> GetDetail(int? UserId, int? ApprId)
        {
            string ssql = ";EXEC SpApprovalStatus_GetDetail @0,@1  ";
            return DbProvider.dbApp.Fetch<ApprovalStatus_DetailStatusModel>(ssql, UserId, ApprId);
        }


        //public ApprovalStatusCheckAgingModel ApprovalStatus_CheckAgingByCustomerCode(int userId, string CustomerCode = "")
        //{
        //    ApprovalStatusCheckAgingModel model = null;

        //    if (CustomerCode != "")
        //    {
        //        string ssql = ";EXEC SpApprovalStatus_GetAgingByCustomer @0 ";
        //        model = DbProvider.dbApp.SingleOrDefault<ApprovalStatusCheckAgingModel>(ssql, CustomerCode);

        //    }
        //    return model;
        //}



    }

    #endregion

}