using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class AdvSearchL5Model
    {
        public string TicketId { get; set; }
        public string Requestor { get; set; }
        public string Assignee { get; set; }
        public string KeyWord { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string RequestType { get; set; }
        public string WTGCertificate { get; set; }
        public string Flex5Model { get; set; }
        public string WTGModel { get; set; }

    }
}