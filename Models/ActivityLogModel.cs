namespace TSD.Models
{
    public class ActivityLogModel
    {
        public long? ActivityId { get; set; }

        public long TicketId { get; set; }

        public string EmpName { get; set; }

        public string EmpCode { get; set; }

        public string Email { get; set; }

        public int Status { get; set; }

        public int ApproverLevel { get; set; }

        public string LogDescription { get; set; }

        public string Remarks { get; set; }

        public string Link { get; set; }

        public string ActionTakenOn { get; set; }

        public string ActionTakenBy { get; set; }

        public string StatusName { get; set; }
        public int Version { get; set; }
        
    }
}