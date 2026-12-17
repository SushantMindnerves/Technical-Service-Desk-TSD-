using System.Collections;

namespace TSD.Models
{
    public class AssigneeModel
    {
        public long AssigneeId { get; set; }
        public string RequestType { get; set; }
        public string Category { get; set; }
        public string AssemblyMain { get; set; }
        public string SubAssembly { get; set; }
        public string WTGModel { get; set; }
        public string Department { get; set; }
        public string CallType { get; set; }
        public string SMEName { get; set; }        
        public string SMEDomainId { get; set; }
        public int ApproverLevel { get; set; }
        public int SCMSLA { get; set; }
        public string SCMQAName { get; set; }
        public string SCMDomainId { get; set; }
        public string SCMEmail { get; set; }
        public int SCMApproverLevel { get; set; }
        public string AssigneeEmail { get; set; }
        public int SLADays { get; set; }
        public string HOD { get; set; }
        public string HOS { get; set; }


        // For L5 Workflow Mohini Garud

        public string Flex5Model { get; set; }
        public string WTGCertificate { get; set; }
        public string LoadFrozen { get; set; }
        public string LoadCondition { get; set; }
        public string WTGLifetime { get; set; }
        public string WTGModelL5 { get; set; }
        public string HubHeight { get; set; }
        public bool IsApproval1 { get; set; }
    }
}