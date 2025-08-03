using System;
using FrontendMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FrontendMVC.Controllers
{
	[Authorize(Roles = "user")]
	public class ProfileController :Controller
	{
		public ProfileController()
		{
		}
    }
}

