using System.ComponentModel.DataAnnotations;

namespace FypProject.Database.Tables
{
    public class Verification
    {
        [Key]
        public int VerficationID { get; set; }
        public string VerficationType { get; set; }
    }
}
