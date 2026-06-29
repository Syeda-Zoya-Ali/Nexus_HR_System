using System.ComponentModel.DataAnnotations;

namespace Nexus_HR_System.Models
{
    // Yeh model login form ke inputs aur validation ko handle karega
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Employee Number daalna zaroori hai.")]
        [Display(Name = "Employee Number")]
        public string EmployeeNo { get; set; }

        [Required(ErrorMessage = "Password daalna zaroori hai.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}