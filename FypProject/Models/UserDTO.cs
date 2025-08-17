namespace FypProject.Models
{
    public class UserDTO
    {
        public long userID { get; set; }
        public string E_IdCard { get; set; }
        public string E_Name { get; set; }
        public string PersonType { get; set; }
        public string Mode { get; set; }
        public string UserImage { get; set; }
        public string Rfid { get; set; }
        public string ConnectionId { get; set; }
        public string Password { get; set; }
        public bool status { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
