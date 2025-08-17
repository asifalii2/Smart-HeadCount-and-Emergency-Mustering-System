using System.ComponentModel.DataAnnotations;

namespace FypProject.Database.Tables
{
    public class Admin
    {
        [Key]
        public int ID { get; set; }
        public string userName { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public bool status { get; set; }
        public DateTime createAt { get; set; }
    }
}
