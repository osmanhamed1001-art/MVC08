using System.ComponentModel.DataAnnotations;

namespace GymManagementG04.ViewModel.Account
{
    public class LoginViewModel
    {
        [Required (ErrorMessage = "Email is Required")]
        [EmailAddress (ErrorMessage ="Enter Valid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        [DataType (DataType.Password)]
        public string Password { get; set; }

        [Display(Name ="Remember Me")]
        public bool RememberMe { get; set; }
    }
}
