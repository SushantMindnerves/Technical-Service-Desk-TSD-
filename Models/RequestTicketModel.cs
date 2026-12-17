using System.Collections.Generic;

namespace TSD.Models
{
    public class RequestTicketModel
    {

        public object Clone()
        {
            return this.MemberwiseClone();
        }
        public long TiketId { get; set; }
        public long gropmasterId { get; set; }
        public int Version { get; set; }
        public string RequesterDomainId { get; set; }
        public string RequesterName { get; set; }
        public string RequesterContact { get; set; }
        public string RequesterEmail { get; set; }
        public string RequestType { get; set; }
        public string Category { get; set; }
        public string AssemblyMain { get; set; }
        public string SubAssembly { get; set; }
        public string SingleSubAssembly { get; set; }
        public string WTGModel { get; set; }
        public string SingleWTGModel { get; set; }
        public string CallType { get; set; }
        public string ChangesRequiredInDoc { get; set; }
        public string ClauseNo { get; set; }
        public string ToBeAmended { get; set; }
        public string Assignee { get; set; }
        public string AssigneeDepartment { get; set; }
        public long AssigneeId { get; set; }
        public string AssigneeRemark1 { get; set; }
        public string AssigneeRemark2 { get; set; }
        public string AssigneeRemark3 { get; set; }
        public string AssigneeRemark4 { get; set; }
        public int ApproverLevel { get; set; }
        public string AssigneeDomainId { get; set; }
        public string AssigneeEmail { get; set; }
        public string SMEDomainId { get; set; }
        public string SMEEmail { get; set; }
        public int SMEApproverLevel { get; set; }
        public int IsErrorCorrection { get; set; }
        public int DocumentChange { get; set; }
        public string HOD { get; set; }
        public string HOS { get; set; }
        public int SLADays { get; set; }
        public int ProposedSLA { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string RequestDiscription { get; set; }
        public string ReasonForRequirement { get; set; }
        public string attachment { get; set; }
        public string ModifiedBy { get; set; }
        public string ActionBy { get; set; }
        public string StartDate { get; set; }
        public string CreatedDate { get; set; }
        public string ResolvedDate { get; set; }
        public string ModifiedDate { get; set; }
        public string ExpCloseDate { get; set; }
        public string Reminder1 { get; set; }
        public string Reminder2 { get; set; }
        public string Escalation1 { get; set; }
        public string Escalation2 { get; set; }
        public string FileNameToUpload { get; set; }
        public string AssigneeQueryDomainId { get; set; }
        public string AssigneeQueryName{ get; set; }
        public string AssigneeQueryEmail { get; set; }
        public string AssigneeQuery { get; set; }
        public string AnswerQuery { get; set; }
        public string CloseReopenRemark { get; set; }
        public string ClosedDate { get; set; }
        public string SearchAssignee { get; set; }
        public bool IsVoileted { get; set; }
        public int DefaultCallForStatus { get; set; }
        public int previousStatus { get; set; }
        public bool IsApproved { get; set; }

        // For L5 Workflow Mohini Garud

        public string Flex5Model { get; set; }
        public string WTGCertificate { get; set; }
        public string LoadFrozen { get; set; }
        public string LoadCondition { get; set; }
        public string WTGLifetime { get; set; }
        public string Department { get; set; }
        public string CustomerName { get; set; }
        public string SiteNo { get; set; }
        public string SiteName { get; set; }
        public string SiteLocation { get; set; }
        public string WTGModelL5 { get; set; }
        public string HubHeight { get; set; }

        public string Link { get; set; }
        public string ReopenCount  { get; set; }
        public string AddTemplate { get; set; }
        public bool IsApproval1 { get; set; }

        public GroupMasterModel GroupMaster {get; set; }

        public string  ExcelComponentData { get; set; }

        public string Type { get; set; }
        public string SingleType { get; set; }
        public string Rating { get; set; }
        public List<string> OtherAffectedWTGModel { get; set; }
        public string SingleRating { get; set; }

        public string Priority { get; set; }
    }
}

