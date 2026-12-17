namespace TSD.Models
{
    public class AttachmentModel
    {
        public long AttachId { get; set; }
        public long TicketId { get; set; }
        public string DomainID { get; set; }
        public string FileName { get; set; }
        public string AttachBy { get; set; }
        public string UUID { get; set; }
        public bool IsDeleted { get; set; }
    }
}