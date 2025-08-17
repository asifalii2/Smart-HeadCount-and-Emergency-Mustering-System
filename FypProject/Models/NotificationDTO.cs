namespace FypProject.Models
{
    public class NotificationDTO
    {
        public long NotifyID { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public long from_userID { get; set; }
        public long to_userID { get; set; }
        public bool isRead { get; set; }
        public DateTime NotifyTime { get; set; }
        public string E_Name { get; set; }
        public string strDate { get; set; }
    }
}
