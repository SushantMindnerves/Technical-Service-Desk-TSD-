namespace TSD.Models
{
    public class ClsResponse
    {
        public bool IsSuccess { get; set; }
        public long Id { get; set; }
        public string Msg { get; set; }
        public bool IsWarn { get; set; }
        public bool IsInfo { get; set; }
        public dynamic sData { get; set; }
    }
}