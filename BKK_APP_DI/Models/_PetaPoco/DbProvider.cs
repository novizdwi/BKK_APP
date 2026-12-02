using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PetaPoco;

using System.Configuration;

namespace Models._PetaPoco
{


    /*
     tambahkan di "public class Record<T> where T:new()"
    - secara default ModifiedColumns hanya akan terdeteksi jika proses update mengunakan "update" langsung di object table (Tm_xxx.Update)
     selain itu akan ModifiedColumns tidak akan berefek
    - maka supaya bisa tangkap saat update dari dbProvider perlukan function getModifiedColumns untuk mengambil odifiedColumns
     untuk selanjutnya akan digunakan pada saat update dari dbProvider
     
    //idu
    public Dictionary<string,bool> getModifiedColumns() {
        return ModifiedColumns;
    }
     */


    public class DbProvider
    {
        const string PetaPocoContextKeyDbApp = "PetaPocoContextKeyDbApp_";

        const string PetaPocoContextKeyDbApp_Name = "PetaPocoContextKeyDbApp_Name_";

        const string PetaPocoContextKeyDbSap = "PetaPocoContextKeyDbSap_";

        const string PetaPocoContextKeyDbSap_Name = "PetaPocoContextKeyDbSap_Name_";

        const string PetaPocoContextKeyDbAppReadonly = "PetaPocoContextKeyDbAppReadonly_";

        public static DbApp dbApp
        {
            get
            {
                if (HttpContext.Current.Items[PetaPocoContextKeyDbApp] == null)
                {
                    DbApp db_ = new DbApp();
                    db_.OneTimeCommandTimeout = 1000;
                    db_.CommandTimeout = 1000;
                    HttpContext.Current.Items[PetaPocoContextKeyDbApp] = db_;
                }

                return (DbApp)HttpContext.Current.Items[PetaPocoContextKeyDbApp];
            }

            //get
            //{
            //    DbApp db_ = new DbApp();
            //    return db_;
            //}


        }

        public static string dbApp_Name
        {
            get
            {
                if (HttpContext.Current.Items[PetaPocoContextKeyDbApp_Name] == null)
                {
                    var connectionString = new System.Data.SqlClient.SqlConnectionStringBuilder(DbProvider.dbApp.ConnectionString);

                    HttpContext.Current.Items[PetaPocoContextKeyDbApp_Name] = connectionString.InitialCatalog;
                }
                return (string)HttpContext.Current.Items[PetaPocoContextKeyDbApp_Name];
            }
        }


        public static DbSap dbSap
        {
            get
            {
                if (HttpContext.Current.Items[PetaPocoContextKeyDbSap] == null)
                {
                    DbSap db_ = new DbSap();
                    db_.CommandTimeout = 1000;
                    HttpContext.Current.Items[PetaPocoContextKeyDbSap] = db_;


                }
                return (DbSap)HttpContext.Current.Items[PetaPocoContextKeyDbSap];
            }

            //get
            //{
            //    DbSap db_ = new DbSap();
            //    return db_;
            //}


        }

        public static string dbSap_Name
        {


            get
            {
                //string testc = ConfigurationManager.ConnectionStrings["SapConnectionString"];

                if (HttpContext.Current.Items[PetaPocoContextKeyDbSap_Name] == null)
                {
                    var connectionString = new System.Data.SqlClient.SqlConnectionStringBuilder(DbProvider.dbSap.ConnectionString);

                    HttpContext.Current.Items[PetaPocoContextKeyDbSap_Name] = connectionString.InitialCatalog;
                }
                return (string)HttpContext.Current.Items[PetaPocoContextKeyDbSap_Name];
            }
        }


        public static DbApp dbAppReadonly
        {
            get
            {
                if (HttpContext.Current.Items[PetaPocoContextKeyDbAppReadonly] == null)
                {
                    //string connString = ConfigurationManager.ConnectionStrings["AppReadonlyConnectionString"].ToString();
                    DbApp db_ = new DbApp("AppReadonlyConnectionString");
                    db_.OneTimeCommandTimeout = 1000;
                    db_.CommandTimeout = 1000;
                    HttpContext.Current.Items[PetaPocoContextKeyDbAppReadonly] = db_;
                }

                return (DbApp)HttpContext.Current.Items[PetaPocoContextKeyDbAppReadonly];
            }

            //get
            //{
            //    DbApp db_ = new DbApp();
            //    return db_;
            //}


        }


    }

}