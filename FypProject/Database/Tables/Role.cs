using System.ComponentModel.DataAnnotations;

namespace FypProject.Database.Tables
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
