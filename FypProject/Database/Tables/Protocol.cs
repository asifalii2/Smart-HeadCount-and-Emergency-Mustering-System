using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypProject.Database.Tables
{
    public class Protocol
    {
        [Key]
        public long ProtocolID { get; set; }
        public string ProtocolName { get; set; }
        public DateTime startingTime { get; set; }
        public DateTime? endingTime { get; set; }

        [NotMapped]
        public int BuildingAreaId { get; set; }
    }
}
