namespace TSD.Models
{
    public class AssigneeMaster
    {
        public long AssigneeId { get; set; }
        public string RequestType { get; set; }
        public string Category { get; set; }
        public string AssemblyMain { get; set; }
        public string SubAssembly { get; set; }
        public string WTGModel { get; set; }
        public string Department { get; set; }
        public string CallType { get; set; }
        public string Flex5Model { get; set; }
        public string WTGCertificate { get; set; }
        public string LoadCondition { get; set; }
        public string WTGLifetime { get; set; }
        public string HubHeight { get; set; }
        public string CustomerName { get; set; }
        public string SiteNo { get; set; }
        public string SiteName { get; set; }
        public string SiteLocation { get; set; }




        public string SCMNameSearch { get; set; }
        public string SCMQAName { get; set; }
        public int SCMApproverLevel { get; set; }
        public int SCMSLA { get; set; }       
        public string SCMDomainId { get; set; }

        public string SMENameSearch { get; set; }
        public string SMEName { get; set; }
        public string SMEDomainId { get; set; }
        public int ApproverLevel { get; set; }
        public int SLADaysSME1 { get; set; }   

        public string SearchApprover2Name { get; set; }
        public string Approver2Name { get; set; }
        public string Approver2DomainId { get; set; }
        public int Approver2Level { get; set; }
        public int Approver2SLA { get; set; }

        public string SearchApprover3Name { get; set; }
        public string Approver3Name { get; set; }
        public string Approver3DomainId { get; set; }
        public int Approver3Level { get; set; }
        public int Approver3SLA { get; set; }      
        
        public string SearchApprover4Name { get; set; }
        public string Approver4Name { get; set; }
        public string Approver4DomainId { get; set; }
        public int Approver4Level { get; set; }
        public int Approver4SLA { get; set; }

       

        public string SearchApprover5Name { get; set; }
        public string Approver5Name { get; set; }
        public string Approver5DomainId { get; set; }
        public int Approver5Level { get; set; }
        public int Approver5SLA { get; set; }

        public string SearchApprover6Name { get; set; }
        public string Approver6Name { get; set; }
        public string Approver6DomainId { get; set; }
        public int Approver6Level { get; set; }
        public int Approver6SLA { get; set; }

        public string HOD { get; set; }
        public string HOS { get; set; }
        public string HODDomainId { get; set; }
        public string HOSDomainId { get; set; }

        public string SAPUserDomainId { get; set; }
        public string SearchSAPUserName { get; set; }
        public string SAPUserName { get; set; }
        public string SAPUserEmail { get; set; }

        public int ProposedSLA { get; set; }
        public int Reminder1 { get; set; }
        public int Reminder2 { get; set; }
        public int Escalation1 { get; set; }
        public int Escalation2 { get; set; }

    }
}