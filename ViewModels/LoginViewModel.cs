using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FrontendMVC.ViewModels
{
	public class LoginViewModel
	{
		public LoginViewModel()
		{
		}
        [EmailAddress]
        [Required(ErrorMessage = "Email Address is required")]
        public string Email { get; set; }


        [PasswordPropertyText]
        [DataType(dataType: DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}

