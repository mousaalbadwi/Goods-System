using System.ComponentModel.DataAnnotations;

namespace GoodsDistributionSystem.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Phone number is required")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
    }
}
