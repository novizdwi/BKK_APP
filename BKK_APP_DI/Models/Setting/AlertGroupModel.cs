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

using DevExpress.Web.ASPxTreeView;
using System.IO;
using Models._Utils;
using Models._PetaPoco;

namespace Models.Setting.AlertGroup
{

    #region Models


    public static class AlertGroupGetList
    { 

    } 

    public class AlertGroupModel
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
        public string GroupName { get; set; }

        public string Description { get; set; }

        public string SortCode { get; set; }  

    }

  

    #endregion

    #region Services

    public class AlertGroupService
    {
      

        public void Add(AlertGroupModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    int Id = 0;

                    Tm_AlertGroup tm_AlertGroup = new Tm_AlertGroup();

                    CopyProperty.CopyProperties(model, tm_AlertGroup, false); 

                    tm_AlertGroup.TransType = "AlertGroup";

                    

                    DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                    tm_AlertGroup.CreatedDate = dtModified;
                    tm_AlertGroup.CreatedUser = model._UserId;
                    tm_AlertGroup.ModifiedDate = dtModified;
                    tm_AlertGroup.ModifiedUser = model._UserId;

                    String keyValue;
                    Id = (int)DbProvider.dbApp.Insert(tm_AlertGroup);
                    keyValue = Id.ToString();

                    


                    SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_AlertGroup), "add", keyValue);

                    scope.Complete();
                }
            }
        }

        public void Update(AlertGroupModel model)
        {
            if (model != null)
            {
                using (var scope = DbProvider.dbApp.GetTransaction())
                {
                    String keyValue;
                    keyValue = model.Id.ToString();

                    SpNotif.SpSysTransNotif(model._UserId,"before", typeof(Tm_AlertGroup), "update", keyValue);

                    Tm_AlertGroup tm_AlertGroup = DbProvider.dbApp.SingleOrDefault<Tm_AlertGroup>((Object)model.Id);

                    if (tm_AlertGroup != null)
                    {

                        var exceptColumns = new string[] { "Id","TransType" };
                        CopyProperty.CopyProperties(model, tm_AlertGroup, false, exceptColumns);

                       

                        DateTime dtModified = DbProvider.dbApp.Single<DateTime>("SELECT GETDATE() AS IDU");

                        tm_AlertGroup.ModifiedDate = dtModified;
                        tm_AlertGroup.ModifiedUser = model._UserId;

                        DbProvider.dbApp.Update(tm_AlertGroup, tm_AlertGroup.getModifiedColumns().Keys); 
                         
                        SpNotif.SpSysTransNotif(model._UserId,"after", typeof(Tm_AlertGroup), "update", keyValue);

                    }



                    scope.Complete();

                }
            }
        }

        public void Delete(AlertGroupModel model)
        {
            if (model != null)
            {
                if (model.Id != 0)
                {
                    DeleteById(model._UserId,model.Id);
                }
            }
        }

        public void DeleteById(int UserId, int id = 0)
        {
            if (id != 0)
            {

                using (var scope = DbProvider.dbApp.GetTransaction())
                {

                    string keyValue = id.ToString();
                    SpNotif.SpSysTransNotif(UserId, "before", typeof(Tm_AlertGroup), "delete", keyValue);
 
                    DbProvider.dbApp.Delete<Tm_AlertGroup>((Object)id);

                    SpNotif.SpSysTransNotif(UserId, "after", typeof(Tm_AlertGroup), "delete", keyValue);

                    scope.Complete();
                }

            }
        }
 

        public AlertGroupModel GetNewModel()
        {
            AlertGroupModel model = new AlertGroupModel();
            

            return model;
        }

        public AlertGroupModel GetById(int id = 0)
        {
            AlertGroupModel model = null;
            if (id != 0)
            {

                Tm_AlertGroup tm_AlertGroup;
                tm_AlertGroup = DbProvider.dbApp.SingleOrDefault<Tm_AlertGroup>((Object)id);

                if (tm_AlertGroup != null)
                {
                    model = new AlertGroupModel();
                    CopyProperty.CopyProperties(tm_AlertGroup, model, false); 
                 
                }
            }

            return model;
        }

        public AlertGroupModel NavFirst()
        {
            AlertGroupModel model = null;

            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_AlertGroup T0   ORDER BY T0.Id ASC "
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);
            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

        public AlertGroupModel NavPrevious(int id = 0)
        {
            AlertGroupModel model = null;


            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_AlertGroup T0   WHERE T0.Id<@Id ORDER BY T0.Id DESC",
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

        public AlertGroupModel NavNext(int id = 0)
        {
            AlertGroupModel model = null;



            var ssql = PetaPoco.Sql.Builder
                    .Append("SELECT TOP 1 T0.Id FROM Tm_AlertGroup T0   WHERE T0.Id>@Id ORDER BY T0.Id ASC",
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

        public AlertGroupModel NavLast()
        {
            AlertGroupModel model = null;


            var ssql = PetaPoco.Sql.Builder
                     .Append("SELECT TOP 1 T0.Id FROM Tm_AlertGroup T0   ORDER BY T0.Id DESC"
                 );

            int? Id = DbProvider.dbApp.ExecuteScalar<int?>(ssql);

            model = this.GetById(Id.HasValue ? Id.Value : 0);

            return model;

        }

 

    }

    #endregion

}