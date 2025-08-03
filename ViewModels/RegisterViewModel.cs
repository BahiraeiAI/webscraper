using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FrontendMVC.ViewModels
{
	public class RegisterViewModel
	{
		public RegisterViewModel()
		{
		}

        [EmailAddress]
        [Required(ErrorMessage = "Email Address is required")]
        public string Email { get; set; }

        [PasswordPropertyText]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }


        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Required(ErrorMessage = "You must confirm your password")]
        public string ConfirmPassword { get; set; }

    }
}

