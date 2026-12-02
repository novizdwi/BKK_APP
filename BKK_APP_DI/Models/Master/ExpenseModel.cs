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

namespace Models.Master.Expense
{

    #region Models

    public static class ExpenseGetList
    { 

    } 

    public class ExpenseModel
    {
        private FormModeEnum _FormModeEnum = FormModeEnum.New;

        public FormModeEnum _FormMode
        {
            get { return this._FormModeEnum; }
            set { this._FormModeEnum = value; }
        }

        public int _UserId { get; set; }

        public int Id { get; set; }         

        [Required(ErrorMessage = "required")]
        public string CoaCode { get; set; }

        [Required(ErrorMessage = "required")]
        public string CoaName { get; set; }

        [Required(ErrorMessage = "required")]
        public string ExpenseName { get; set; }

    }
    #endregion

    #region Services

    public class ExpenseService : IMasterService<ExpenseModel, int>
    {

        public void Add(ExpenseModel model)
        {
            if (model != null)
            {
                using (var scope = new TransactionScope())
                {


                    Tm_Expense tm_Expense = new Tm_Expense();


                    CopyProperty.CopyProperties(model, tm_Expense, false);

                    tm_Expense.TransType = "Expense";


                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_Expense.CreatedDate = dtModified;
                    tm_Expense.CreatedUser = model._UserId;
                    tm_Expense.ModifiedDate = dtModified;
                    tm_Expense.ModifiedUser = model._UserId;


                    string keyValue;
                    keyValue = ((int)DbProvider.dbApp.Insert(tm_Expense)).ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Expense), "add", keyValue);


                    scope.Complete();
                }
            }
        }

        public void Update(ExpenseModel model)
        {
            if (model != null)
            {
                using (var scope = new TransactionScope())
                {

                    string keyValue;
                    keyValue = model.Id.ToString();
                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_Expense), "update", keyValue);

                    Tm_Expense tm_Expense = DbProvider.dbApp.SingleOrDefault<Tm_Expense>((Object)model.Id);

                    if (tm_Expense != null)
                    {
                        var exceptColumns = new string[] { "Id", "TransType" };
                        CopyProperty.CopyProperties(model, tm_Expense, false, exceptColumns);


                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_Expense.ModifiedDate = dtModified;
                        tm_Expense.ModifiedUser = model._UserId;


                        DbProvider.dbApp.Update(tm_Expense, tm_Expense.getModifiedColumns().Keys);

                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_Expense), "update", keyValue);
                    }

                    scope.Complete();

                }

            }
        }

        public void Delete(ExpenseModel model)
        {
            if (model != null)
            {
                DeleteById(model._UserId,model.Id);
            }
        }

        public void DeleteById(int UserId, int id = 0)
        {
            if (id != 0)
            {
                using (var scope = new TransactionScope())
                {

                    string keyValue = id.ToString();
                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_Expense), "delete", keyValue);

                    DbProvider.dbApp.Delete<Tm_Expense>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_Expense), "delete", keyValue);

                    scope.Complete();
                }

            }
        }

        public ExpenseModel GetNewModel()
        {
            ExpenseModel model = new ExpenseModel();
            return model;
        }

        public ExpenseModel GetById(int id = 0)
        {
            ExpenseModel model = null;
            if (id != 0)
            {

                Tm_Expense tm_Expense;
                tm_Expense = DbProvider.dbApp.SingleOrDefault<Tm_Expense>((Object)id);

                if (tm_Expense != null)
                {
                    model = new ExpenseModel();
                    CopyProperty.CopyProperties(tm_Expense, model, false);
                }
            }

            return model;
        }

        public ExpenseModel NavFirst()
        {
            ExpenseModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Expense T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public ExpenseModel NavPrevious(int id = 0)
        {
            ExpenseModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Expense T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);


            if (Id != null)
            {
                model = this.GetById(Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = this.NavFirst();
            }

            return model;
        }

        public ExpenseModel NavNext(int id = 0)
        {
            ExpenseModel model = null;

            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_Expense T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
                       new
                       {
                           Id = id
                       }
                );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            if (Id != null)
            {
                model = this.GetById(Id.HasValue ? Id.Value : 0);
            }
            else
            {
                model = model = this.NavLast();
            }


            return model;

        }

        public ExpenseModel NavLast()
        {
            ExpenseModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_Expense T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

    }

    #endregion

}