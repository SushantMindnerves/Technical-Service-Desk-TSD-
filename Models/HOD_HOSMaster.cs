namespace TSD.Models
{
    public class HOD_HOSMaster
    {
        public long id { get; set; }
        
        public string Department { get; set; }

        public string SMENameSearch { get; set; }
        public string SMEName { get; set; }
        public string SMEDomainId { get; set; }

        public string HODNameSearch { get; set; }
        public string HODName { get; set; }        
        public string HODDomainId { get; set; }

        public string HOSNameSearch { get; set; }
        public string HOSName { get; set; }
        public string HOSDomainId { get; set; }

    }
}