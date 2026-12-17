using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class RequestDeputy
    {
        public long Id { get; set; }        
        public string DomainId { get; set; }                     
        public string DeputyDomainId { get; set; }        
        public string DeputyName { get; set; }        
        public string DeputyMail { get; set; }        
        public string DeputyNameId { get; set; }        
        public string FromDate { get; set; }
        public string ToDate { get; set; }       
    }
}