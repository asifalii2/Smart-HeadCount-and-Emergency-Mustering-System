using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class BuildingArea
    {
        [Key]
        public int BuildingAreaId { get; set; }
        public string BuildingAreaPoint { get; set; }
        public bool life { get; set; }


        // Device Setup
        public int DeviceId { get; set; }
        [ForeignKey("DeviceId")]
        public Devices Device_Id { get; set; }
    }
}
