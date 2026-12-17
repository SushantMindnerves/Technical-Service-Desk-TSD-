using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class SuzlonActiveUserResult
    {
        public bool IsActive { get; set; } = false;
        public string DomainId { get; set; } = String.Empty;
        public string Name { get; set; } = String.Empty;      
        public string Message { get; set; } = String.Empty;
        public string EmailId { get; set; } = String.Empty;
        public string Department { get; set; } = String.Empty;
        public string ContactNumber { get; set; } = String.Empty;
        public string MobileNumber { get; set; } = String.Empty;
    }
}