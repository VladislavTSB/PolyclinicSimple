using System.ComponentModel.DataAnnotations;

namespace PolyclinicSimple.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = "";
        public string? Password { get; set; }
    }
}