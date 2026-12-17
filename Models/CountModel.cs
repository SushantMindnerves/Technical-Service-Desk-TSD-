using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class CountModel
    {
        public long AllCount { get; set;  }        
        public long OpenCount { get; set;}
        public long ResolvedCount { get; set;}
        public long ClosedCount { get; set;}
        public long InProgressCount { get; set;}
        public long QueryToUserCount { get; set;}
        public long RejectCount { get; set;}
        public long ReopenCount { get; set;}
        public long ApprovedCount { get; set;}
        public long TransferCallCount { get; set;}
        public long Re_categorize_Request { get; set;}
    }
}