using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class PartialTaskListClass
    {
        public List<RequestTicketModel> Mytask { get; set; }

        public List<RequestTicketModel> MyInstance { get; set; }
    }
}