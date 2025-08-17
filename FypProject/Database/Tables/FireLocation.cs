using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class FireLocation
    {
        [Key]
        public long fireLocID { get; set; }
        public DateTime recordTime { get; set; }
        public long ProtocolID { get; set; }
        [ForeignKey("ProtocolID")]
        public Protocol Protocol_ID { get; set; }
        
        public int BuildingAreaId { get; set; }
        [ForeignKey("BuildingAreaId")]
        public BuildingArea BuildingArea_Id { get; set; }
    }
}
