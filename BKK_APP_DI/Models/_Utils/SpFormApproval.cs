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
    public class SpFormApproval
    {

        public static SpFormApprovalMessage SpSysFormApproval(string formCode, long? Id)
        {
            
            var ssql = PetaPoco.Sql.Builder
               .Append(";EXEC [SpSysFormApproval] @FormCode, @Id  ",
               new
               {
                   FormCode = formCode,
                   Id = Id 
               }
           );

            SpFormApprovalMessage massage = DbProvider.dbApp.Single<SpFormApprovalMessage>(ssql);

            return massage;
            
        } 

    }

    public class SpFormApprovalMessage
    {
        public int approval { set; get; }
        public String approval_message { set; get; }
    }
}