using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Models.Api
{
    public class ServiceResult
    {
        public string ResultType { get; set; }
        public string ResultDescription { get; set; }
        public IEnumerable ResultData { get; set; }
    }
}
