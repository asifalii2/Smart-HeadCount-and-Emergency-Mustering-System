namespace FypProject.Models
{
    public class ProtocolDetailsDTO
    {
        public long ProtocolID { get; set; }
        public string ProtocolName { get; set; }
        public string location { get; set; }
        public DateTime startingTime { get; set; }
        public DateTime endingTime { get; set; }
        public long employeeTrackID { get; set; }
        public DateTime enteringTime { get; set; }
        public DateTime exitTime { get; set; }
        public int Entry_VerficationID { get; set; }
        public int Exit_VerficationID { get; set; }
        public long userID { get; set; }
        public int BuildingAreaId { get; set; }
        public string BuildingAreaPoint { get; set; }
        public int DeviceId { get; set; }
        public string RoleName { get; set; }
        public string UserImage { get; set; }
        public string E_IdCard { get; set; }
        public string E_Name { get; set; }
        public long fireLocID { get; set; }
        public DateTime recordTime { get; set; }
        public int fireAreaId { get; set; }
        public string fireareaPoint { get; set; }
        public DateTime datetime { get; set; }

    }
}
