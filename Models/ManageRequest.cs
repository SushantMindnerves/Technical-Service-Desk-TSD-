namespace TSD.Models
{
    public class ManageRequest
    {        
    
       public string ApproverName { get; set; }
       public string DomainId { get; set; }
       public string Email { get; set; }
       public string Status { get; set; }
       public string LogDescription { get; set; }
       public string Remarks { get; set; }
       public string CreatedOn { get; set; }
       public int ApproverLevel { get; set; }
    }
}