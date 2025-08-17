
namespace FypProject.Models
{
    public class UserEntity
    {
        //Create User FIelds:
        public string E_IdCard { get; set; }
        public string E_Name { get; set; }
        public string PersonType { get; set; }
        public string Mode { get; set; }
        public string UserImage { get; set; }
        public bool status { get; set; }
        public IFormFile postedImg { get; set; }
    }
}