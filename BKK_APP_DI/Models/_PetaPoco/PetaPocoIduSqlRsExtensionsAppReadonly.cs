using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

using System.Data.SqlClient;
using System.Data;

using Models._PetaPoco;

namespace PetaPoco
{
    public static class PetaPocoIduSqlRsExtensionsAppReadonly
    {
        public static SqlDataReader IduGetSqlDataReader(string StrSql)
        {
            SqlConnection SqlConn = (SqlConnection)DbProvider.dbAppReadonly.Connection;
            if (SqlConn == null)
            {
                DbProvider.dbAppReadonly.OpenSharedConnection();
                SqlConn = (SqlConnection)DbProvider.dbAppReadonly.Connection;
            }

            SqlCommand cmd = new SqlCommand(StrSql, SqlConn);
          
            return cmd.ExecuteReader(CommandBehavior.SchemaOnly);
        }

        public static DataView IduGetDataView(PetaPoco.Sql sql)
        {

            DataSet Ds;
            Ds = IduGetDataSet(sql);
            DataView Dv = new DataView(Ds.Tables[0]);
            return Dv;
        }
         

        public static DataTable IduGetDataTable(PetaPoco.Sql sql)
        {
            DataSet Ds;
            Ds = IduGetDataSet(sql);
            return Ds.Tables[0];
        }
         

        public static DataSet IduGetDataSet(PetaPoco.Sql sql)
        {

            //var ssql = PetaPoco.Sql.Builder
            //      .Append("SELECT * FROM Item WHERE ItemCode=@ItemCode",
            //      new
            //      {
            //          ItemCode = "item01"
            //      }
            //      );

            SqlConnection SqlConn = (SqlConnection)DbProvider.dbAppReadonly.Connection;
            if (SqlConn == null)
            {
                DbProvider.dbAppReadonly.OpenSharedConnection();
                SqlConn = (SqlConnection)DbProvider.dbAppReadonly.Connection;
            }

            var ds = new DataSet();

            SqlCommand command = (SqlCommand)DbProvider.dbAppReadonly.CreateCommand(SqlConn, sql.SQL, sql.Arguments);

            var adapter = new SqlDataAdapter(command);

            adapter.Fill(ds); 

            return ds;
        }
         

    }
}