namespace FypProject.Models
{
    public class EmployeePositioningDTO
    {
        public long ID { get; set; }
        public DateTime dateTime { get; set; }
        public long userID { get; set; }
        public int BuildingAreaId { get; set; }
        public long employeeTrackID { get; set; }
        public DateTime enteringTime { get; set; }
        public DateTime exitTime { get; set; }
        public long ProtocolID { get; set; }
        public int Entry_VerficationID { get; set; }
        public int Exit_VerficationID { get; set; }
        public string DeviceName { get; set; }
    }
}
