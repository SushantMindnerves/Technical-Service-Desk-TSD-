using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class DeputyAdmin
    {
        public long Id { get; set; }

        public string UserDomainId { get; set; }
        public string UserName { get; set; }
        public string UserMail { get; set; }

        public string DeputyDomainId { get; set; }        
        public string DeputyName { get; set; }        
        public string DeputyMail { get; set; }        

        public string FromDate { get; set; }
        public string ToDate { get; set; }       
    }
}