using System.Collections.Generic;

namespace TSD.Models
{
    public class RequestTicketModelForExport
    {
        public long TiketId { get; set; }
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
        public string Assignee { get; set; }
        public string AssigneeDepartment { get; set; }
        public long AssigneeId { get; set; }
        public string AssigneeRemark1 { get; set; }
        public string CloseRemark { get; set; }
        public string ReOpenRemark { get; set; }
        public string AssigneeRemark2 { get; set; }
        public string AssigneeRemark3 { get; set; }
        public string AssigneeRemark4 { get; set; }
        public int ApproverLevel { get; set; }
        public string AssigneeDomainId { get; set; }
        public string AssigneeEmail { get; set; }
        public string SMEDomainId { get; set; }
        public string SMEEmail { get; set; }
        public int SMEApproverLevel { get; set; }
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
        public string AssigneeQuery { get; set; }
        public string AnswerQuery { get; set; }
        public string CloseReopenRemark { get; set; }
        public string ClosedDate { get; set; }   
        public string Action_Taken_By_Name { get; set; }
        public string Action_Taken_By_DomainId { get; set; }
        public string Action { get; set; }
        public string Action_Time { get; set; }
        public int SLA_Timeline { get; set; }
        public string SLA_Violation_Status { get; set; }
        public string IsReopened { get; set; }

        public string ChangesRequiredInDoc { get; set; }
        public string ClauseNo { get; set; }
        public string ToBeAmended { get; set; }
        public int IsErrorCorrection { get; set; }
        public int DocumentChange { get; set; }
        // for Workflow L5
        public string Flex5Model { get; set; }
        public string HubHeight { get; set; }

        public string WTGCertificate { get; set; }
        public string LoadCondition { get; set; }
        public string WTGLifetime { get; set; }
        public string CustomerName { get; set; }
        public string SiteName { get; set; }
        public string SiteNo { get; set; }
        public string SiteLocation { get; set; }

        public string SCMData { get; set; }
        public string Approver1Data { get; set; }
        public string Approver2Data { get; set; }
        public string Approver3Data { get; set; }
        public string Approver4Data { get; set; }
        public string Approver5Data { get; set; }
        public string Approver6Data { get; set; }        

        public ManageRequest SCMDataobj { get; set; }
        public ManageRequest SMEDataobj { get; set; }
        public ManageRequest Approver1Obj { get; set; }
        public ManageRequest Approver2Obj { get; set; }
        public ManageRequest Approver3Obj { get; set; }
        public ManageRequest Approver4Obj { get; set; }
        public ManageRequest Approver5Obj { get; set; }

        public string Type { get; set; }
        public string SingleType { get; set; }
        public string Rating { get; set; }
        public string OtherAffectedWTGModel { get; set; }
        public string SingleRating { get; set; }
    }
}

