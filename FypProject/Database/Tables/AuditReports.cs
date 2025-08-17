using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class AuditReports
    {
        [Key]
        public long AuditID { get; set; }
        public long userID { get; set; }
        [ForeignKey("userID")]
        public User user_Id { get; set; }

        public string? Controller { get; set; }
        public string? ActionResult { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
        public DateTime ActionTime { get; set; }

    }
}
