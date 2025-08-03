using System;
using FrontendMVC.Data;
using FrontendMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Web;

namespace FrontendMVC.Controllers
{
	public class AccountController :Controller
	{

        private readonly UserManager<IdentityUser> _UserManager;
        private readonly SignInManager<IdentityUser> _SigninManager;
        private readonly AppDbContext _DbContext;
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, AppDbContext appDb)
        {
            _SigninManager = signInManager;
            _UserManager = userManager;
            _DbContext = appDb;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            IdentityUser? User = await _UserManager.FindByEmailAsync(loginViewModel.Email);
            if (User is not null)
            {
                bool passwordCheck = await _UserManager.CheckPasswordAsync(User, loginViewModel.Password);
                if (passwordCheck)
                {
                    var result = await _SigninManager.PasswordSignInAsync(User, loginViewModel.Password, true, true);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "home");
                    }
                }
                TempData["Error"] = "Wrong Credentials, try again";
                return View(loginViewModel);

            }

            TempData["Error"] = "Wrong Credentials, try again , User Doesn't exist";
            return View(loginViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel RViewModel)
        {
            ViewBag.PasswordError = null;
            ViewData["Error"] = null;
            if (!ModelState.IsValid)
            {
                return View(RViewModel);
            }

            IdentityUser? User = await _UserManager.FindByEmailAsync(RViewModel.Email);
            if (User is not null)
            {
                ViewData["Error"] = "The email is already in use, try using another email";
                return View(RViewModel);
            }

            IdentityUser user = new IdentityUser
            {
                Email = RViewModel.Email,
                UserName = RViewModel.Email
            };
            using (_DbContext.Database.BeginTransaction())
            {
                try
                {
                    IdentityResult Result = await _UserManager.CreateAsync(user, RViewModel.Password);
                    if (Result.Succeeded)
                    {
                        IdentityResult result = await _UserManager.AddToRoleAsync(user, UserRoles.User);
                        if (result.Succeeded)
                        {
                            Console.WriteLine($" {result.Succeeded}");


                            var token = await _UserManager.GenerateEmailConfirmationTokenAsync(user);

                            // Encode token
                            var encodedToken = HttpUtility.UrlEncode(token);

                            var confirmationLink = Url.Action(nameof(ConfirmEmail), "Account",
                                new { userId = user.Id, token = encodedToken }, Request.Scheme);

                            //await _EmailSender.SendEmailAsync(
                            //    user.Email,
                            //    "Confirm your email",
                            //    $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.");

                            //return RedirectToAction("RegisterConfirmation");
                        }

                        else
                        {
                            Console.WriteLine("role asigning was not successful");
                            ViewData["RoleAssigningError"] = " role asigning was not successful";
                            throw new Exception("role asigning was not successful / email was not sent");
                        }
                    }

                    else
                    {
                        ViewBag.PasswordError = Result.Errors.Select(e => e.Description).ToList();
                        foreach (var item in Result.Errors.Select(e => e.Description).ToList())
                        {
                            Console.WriteLine(item);
                        }
                        Console.WriteLine("user Creation was not successful");
                        throw new Exception("user Creation was not successful");
                    }
                    await _DbContext.SaveChangesAsync();
                    _DbContext.Database.CommitTransaction();
                    Console.WriteLine("transaction was successfull");
                    return RedirectToAction("RegisterationSuccess", "Account");
                }
                catch
                {
                    await _DbContext.Database.RollbackTransactionAsync();
                    Console.WriteLine("transaction was rolled back");
                    return View(RViewModel);
                }
            }

        }
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null) return BadRequest();

            var user = await _UserManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var result = await _UserManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return View("RegisterationSuccess");
            }

            return View("Error");
        }

        [HttpGet]
        public IActionResult RegisterConfirmation() // user is added but not validated/confirmed
        {
            return View(); // Tell the user to check their email
        }


        public IActionResult RegisterationSuccess() // fullResigration success
        {
            return View();
        }
    }
}

