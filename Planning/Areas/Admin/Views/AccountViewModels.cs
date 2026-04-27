using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Planning.Models
{
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        //[Display(Name = "Email")]
        [Display(Name = "इमेल")]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        //[Display(Name = "Password")]
        [Display(Name = "पासवर्ड")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

        [Display(Name = "रोल")]
        public string Role { get; set; }

        [Display(Name = "रोल")]
        public string RoleId { get; set; }

        public string Userid { get; set; }

        public string[] rolelist { get; set; }
        public List<LoginViewModel> LoginViewModelList { get; set; }



    }

    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        //[Display(Name = "Email")]
        [Display(Name = "इमेल")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        //[Display(Name = "Password")]
        [Display(Name = "पासवर्ड")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "पासवर्ड सुनिश्चित गर्नुहोस")]
        [Compare("Password", ErrorMessage = "पासवर्ड र पुष्टिकरण पासवर्ड मेल खाएन।")]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        [Display(Name = "User Type")]
        public int UserType { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        //[Display(Name = "Email")]
        [Display(Name = "इमेल")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        //[Display(Name = "Password")]
        [Display(Name = "पासवर्ड")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "पासवर्ड सुनिश्चित गर्नुहोस")]
        [Compare("Password", ErrorMessage = "पासवर्ड र पुष्टिकरण पासवर्ड मेल खाएन।")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
