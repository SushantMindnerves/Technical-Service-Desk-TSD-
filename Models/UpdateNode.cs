using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class UpdateNode
    {
        public string RequestType{ get; set; }
        public string Category { get; set; }
        public string AssemblyMain { get; set; }
        public string SubAssembly { get; set; }
        public string WTGModel { get; set; }
        public string Flex5Model { get; set; }
        public string WTGCertificate { get; set; }
        public string LoadCondition { get; set; }
        public string WTGLifetime { get; set; }
        public string WTGModelL5 { get; set; }
        public string HubHeight { get; set; }

        
    }
}