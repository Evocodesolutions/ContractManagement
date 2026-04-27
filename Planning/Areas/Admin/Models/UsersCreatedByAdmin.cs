using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models
{
    public class UsersCreatedByAdmin
    {
        [Required]
        [EmailAddress]
        [Display(Name = "इमेल")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "पासवर्ड")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "पासवर्ड सुनिश्चित गर्नुहोस")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "पासवर्ड र पुष्टिकरण पासवर्ड मेल खाएन।")]
        public string ConfirmPassword { get; set; }
        [Display(Name = "User Type")]
        public int? UserType { get; set; }
    }
}