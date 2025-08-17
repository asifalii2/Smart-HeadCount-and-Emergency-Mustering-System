using System.ComponentModel.DataAnnotations;

namespace FypProject.Database.Tables
{
    public class Devices
    {
        [Key]
        public int DeviceId { get; set; }

        [Required(ErrorMessage = "Device Name is required.")]
        [StringLength(50, ErrorMessage = "Device Name can't be longer than 50 characters.")]
        public string DeviceName { get; set; }

        [Required(ErrorMessage = "Ip Address is required.")]
        [StringLength(50, ErrorMessage = "Ip Address can't be longer than 50 characters.")]
        public string IpAddress { get; set; }
    }
}
