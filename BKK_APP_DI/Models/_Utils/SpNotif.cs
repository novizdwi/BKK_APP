using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PetaPoco;

using Models._Utils;
using Models._PetaPoco;

using Models._Sap;
using SAPbobsCOM;

namespace Models._Utils
{
    public class SpNotif
    {


        //petapoco conn
        public static Boolean SpSysTransNotif(int userId, string category, Type clazz, string transType, string fieldValues)
        {
            //IMapper defaultMapper = null;
            //defaultMapper = new ConventionMapper();
            //var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysTransNotif(userId, category, clazz, transType, fieldValues, "");
        }

        public static Boolean SpSysTransNotif(int userId, string category, Type clazz, string transType, string fieldValues, string fieldParentValues)
        {
            IMapper defaultMapper = null;
            defaultMapper = new ConventionMapper();
            var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysTransNotif(userId, category, pd.TableInfo.TableName, transType, pd.TableInfo.PrimaryKey, fieldValues, fieldParentValues);
        }

        public static Boolean SpSysTransNotif(int userId, string category, string objCode, string transType, string fieldKeys, string fieldValues)
        {
            return SpNotif.SpSysTransNotif(userId, category, objCode, transType, fieldKeys, fieldValues, "");
        }

        public static Boolean SpSysTransNotif(int userId, string category, string objCode, string transType, string fieldKeys, string fieldValues, string fieldParentValues)
        {
            string errorMassage;

            var ssql = PetaPoco.Sql.Builder
               .Append(";EXEC [SpSysTransNotif] @UserId, @Category, @ObjCode, @TransType, @FieldKeys, @FieldValues, @FieldParentValues ",
               new
               {
                   UserId = userId,
                   Category = category,
                   ObjCode = objCode,
                   TransType = transType,
                   FieldKeys = fieldKeys,
                   FieldValues = fieldValues,
                   FieldParentValues = fieldParentValues
               }
           );

            SpNotifMessage massage = DbProvider.dbApp.Single<SpNotifMessage>(ssql);


            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                throw new Exception(errorMassage);
            }

        }

        public static Boolean SpSysPrintLayoutNotif(string controler, string fieldValues, int userId)
        {
            string errorMassage;

            var ssql = PetaPoco.Sql.Builder
               .Append(";EXEC [SpSysPrintLayoutNotif] @Controler, @FieldValues, @UserId ",
               new
               {
                   Controler = controler,
                   FieldValues = fieldValues,
                   UserId = userId
               }
           );

            SpNotifMessage massage = DbProvider.dbApp.Single<SpNotifMessage>(ssql);


            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                //errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                //throw new Exception(errorMassage);
                return false;
            }
        }

        //petapoco conn : Controller
        public static Boolean SpSysControllerTransNotif(int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues)
        {
            //IMapper defaultMapper = null;
            //defaultMapper = new ConventionMapper();
            //var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerTransNotif(userId, ControllerName, category, clazz, transType, fieldValues, "");
        }

        public static Boolean SpSysControllerTransNotif(int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues, string fieldParentValues)
        {
            IMapper defaultMapper = null;
            defaultMapper = new ConventionMapper();
            var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerTransNotif(userId, ControllerName, category, pd.TableInfo.TableName, transType, pd.TableInfo.PrimaryKey, fieldValues, fieldParentValues);
        }

        public static Boolean SpSysControllerTransNotif(int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues)
        {
            return SpNotif.SpSysControllerTransNotif(userId, ControllerName, category, objCode, transType, fieldKeys, fieldValues, "");
        }

        public static Boolean SpSysControllerTransNotif(int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues, string fieldParentValues)
        {
            string errorMassage;

            var ssql = PetaPoco.Sql.Builder
               .Append(";EXEC [Sp" + ControllerName + "__TransNotif] @UserId, @Category, @ObjCode, @TransType, @FieldKeys, @FieldValues, @FieldParentValues ",
               new
               {
                   UserId = userId,
                   Category = category,
                   ObjCode = objCode,
                   TransType = transType,
                   FieldKeys = fieldKeys,
                   FieldValues = fieldValues,
                   FieldParentValues = fieldParentValues
               }
           );

            SpNotifMessage massage = DbProvider.dbApp.Single<SpNotifMessage>(ssql);


            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                throw new Exception(errorMassage);
            }

        }

        //SAP DI API conn : Controller
        public static Boolean SpSysControllerTransNotif(SAPbobsCOM.Company oCompany, int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues)
        {
            //IMapper defaultMapper = null;
            //defaultMapper = new ConventionMapper();
            //var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerTransNotif(oCompany, userId, ControllerName, category, clazz, transType, fieldValues, "");
        }

        public static Boolean SpSysControllerTransNotif(SAPbobsCOM.Company oCompany, int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues, string fieldParentValues)
        {
            IMapper defaultMapper = null;
            defaultMapper = new ConventionMapper();
            var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerTransNotif(oCompany, userId, ControllerName, category, pd.TableInfo.TableName, transType, pd.TableInfo.PrimaryKey, fieldValues, fieldParentValues);
        }

        public static Boolean SpSysControllerTransNotif(SAPbobsCOM.Company oCompany, int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues)
        {
            return SpNotif.SpSysControllerTransNotif(oCompany, userId, ControllerName, category, objCode, transType, fieldKeys, fieldValues, "");
        }


        public static Boolean SpSysControllerTransNotif(SAPbobsCOM.Company oCompany, int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues, string fieldParentValues)
        {
            string errorMassage;


            SAPbobsCOM.Recordset rs = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            string ssql = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[Sp" + ControllerName + "__TransNotif] " + userId.ToString() + ",'" + category + "','" + objCode + "','" + transType + "','" + fieldKeys + "','" + fieldValues + "','" + fieldParentValues + "'";
            rs = _Utils.SapCompany.GetRs(oCompany, ssql);

            SpNotifMessage massage = new SpNotifMessage();
            massage.error = rs.Fields.Item("error").Value;
            massage.error_message = rs.Fields.Item("error_message").Value;


            SapCompany.CleanUp(rs);

            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                throw new Exception(errorMassage);
            }

        }


        //petapoco conn : Controller Validate before post to sap
        public static Boolean SpSysControllerSapValidate(int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues)
        {
            //IMapper defaultMapper = null;
            //defaultMapper = new ConventionMapper();
            //var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerSapValidate(userId, ControllerName, category, clazz, transType, fieldValues, "");
        }

        public static Boolean SpSysControllerSapValidate(int userId, string ControllerName, string category, Type clazz, string transType, string fieldValues, string fieldParentValues)
        {
            IMapper defaultMapper = null;
            defaultMapper = new ConventionMapper();
            var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysControllerSapValidate(userId, ControllerName, category, pd.TableInfo.TableName, transType, pd.TableInfo.PrimaryKey, fieldValues, fieldParentValues);
        }

        public static Boolean SpSysControllerSapValidate(int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues)
        {
            return SpNotif.SpSysControllerSapValidate(userId, ControllerName, category, objCode, transType, fieldKeys, fieldValues, "");
        }

        public static Boolean SpSysControllerSapValidate(int userId, string ControllerName, string category, string objCode, string transType, string fieldKeys, string fieldValues, string fieldParentValues)
        {
            string errorMassage;

            var ssql = PetaPoco.Sql.Builder
               .Append(";EXEC [Sp" + ControllerName + "__SapValidate] @UserId, @Category, @ObjCode, @TransType, @FieldKeys, @FieldValues, @FieldParentValues ",
               new
               {
                   UserId = userId,
                   Category = category,
                   ObjCode = objCode,
                   TransType = transType,
                   FieldKeys = fieldKeys,
                   FieldValues = fieldValues,
                   FieldParentValues = fieldParentValues
               }
           );

            SpNotifMessage massage = DbProvider.dbApp.Single<SpNotifMessage>(ssql);


            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                throw new Exception(errorMassage);
            }

        }


        //SAP DI API conn
        public static Boolean SpSysTransNotif(SAPbobsCOM.Company oCompany, int userId, string category, Type clazz, string transType, string fieldValues)
        {
            //IMapper defaultMapper = null;
            //defaultMapper = new ConventionMapper();
            //var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysTransNotif(oCompany, userId, category, clazz, transType, fieldValues, "");
        }

        public static Boolean SpSysTransNotif(SAPbobsCOM.Company oCompany, int userId, string category, Type clazz, string transType, string fieldValues, string fieldParentValues)
        {
            IMapper defaultMapper = null;
            defaultMapper = new ConventionMapper();
            var pd = PocoData.ForType(clazz, defaultMapper);
            return SpNotif.SpSysTransNotif(oCompany, userId, category, pd.TableInfo.TableName, transType, pd.TableInfo.PrimaryKey, fieldValues, fieldParentValues);
        }

        public static Boolean SpSysTransNotif(SAPbobsCOM.Company oCompany, int userId, string category, string objCode, string transType, string fieldKeys, string fieldValues)
        {
            return SpNotif.SpSysTransNotif(oCompany, userId, category, objCode, transType, fieldKeys, fieldValues, "");
        }


        public static Boolean SpSysTransNotif(SAPbobsCOM.Company oCompany, int userId, string category, string objCode, string transType, string fieldKeys, string fieldValues, string fieldParentValues)
        {
            string errorMassage;


            SAPbobsCOM.Recordset rs = oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            string ssql = "EXEC [" + DbProvider.dbApp_Name + "].dbo.[SpSysTransNotif] " + userId.ToString() + ",'" + category + "','" + objCode + "','" + transType + "','" + fieldKeys + "','" + fieldValues + "','" + fieldParentValues + "'";
            rs = _Utils.SapCompany.GetRs(oCompany, ssql);

            SpNotifMessage massage = new SpNotifMessage();
            massage.error = rs.Fields.Item("error").Value;
            massage.error_message = rs.Fields.Item("error_message").Value;


            if (massage.error == 0)
            {
                return true;
            }
            else
            {
                errorMassage = string.Format("[VALIDATION] {0} - {1}", massage.error, massage.error_message);
                throw new Exception(errorMassage);
            }

        }



    }

    public class SpNotifMessage
    {
        public int error { set; get; }
        public String error_message { set; get; }
    }
}