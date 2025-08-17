using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class Notifications
    {
        [Key]
        public long NotifyID { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public long from_userID { get; set; }
        [ForeignKey("from_userID")]
        public User from_user_Id { get; set; }

        public long? to_userID { get; set; }
        [ForeignKey("to_userID")]
        public User to_user_Id { get; set; }
        public bool isRead { get; set; }
        public DateTime NotifyTime { get; set; }
    }
}
