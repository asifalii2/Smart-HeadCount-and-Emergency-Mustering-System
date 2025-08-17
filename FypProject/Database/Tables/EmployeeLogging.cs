using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class EmployeeLogging
    {
        [Key]
        public long ID { get; set; }
        public DateTime dateTime { get; set; }

        //User Setup
        public long userID { get; set; }
        [ForeignKey("userID")]
        public User user_Id { get; set; }

        //Building Area Setup
        public int BuildingAreaId { get; set; }
        [ForeignKey("BuildingAreaId")]
        public BuildingArea BuildingArea_Id { get; set; }
    }
}
