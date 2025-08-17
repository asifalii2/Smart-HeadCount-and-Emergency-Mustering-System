using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace FypProject.Database.Tables
{
    public class EmployeeTracking
    {
        [Key]
        public long employeeTrackID { get; set; }
        public DateTime enteringTime { get; set; }
        public DateTime? exitTime { get; set; }

        // Protocol Setup
        public long? ProtocolID { get; set; }
        [ForeignKey("ProtocolID")]
        public Protocol Protocol_ID { get; set; }


        //Verification Setup
        public int Entry_VerficationID { get; set; }
        [ForeignKey("Entry_VerficationID")]
        public Verification EntryVerficationID { get; set; }

        public int? Exit_VerficationID { get; set; }
        [ForeignKey("Exit_VerficationID")]
        public Verification ExitVerficationID { get; set; }

        //User Setup
        public long userID { get; set; }
        [ForeignKey("userID")]
        public User user_Id { get; set; }

        //Building Area Setup
        public int? BuildingAreaId { get; set; }
        [ForeignKey("BuildingAreaId")]
        public BuildingArea BuildingArea_Id { get; set; }

        [NotMapped]
        public string DeviceName { get; set; }
    }
}
