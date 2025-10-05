using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    //[AllowAnonymous]
    //Account Controller  inherit from Controller ==> Account Controller is a controller [Inheritance]
    //Account Controller  contain/have  UserManager and SignInManager ==> Association(Aggregation or Composition)
    public class AccountController(UserManager<ApplicationUser> _userManager,
        SignInManager<ApplicationUser> _signInManager) : Controller
    {
        //Register , SignIn, SignOut
        #region Register
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel registerViewModel)
        {

            if (!ModelState.IsValid) return View(registerViewModel);
            var user = new ApplicationUser
            {
               Email = registerViewModel.Email,
                UserName = registerViewModel.Username,
                FirstName = registerViewModel.FirstName,
                LastName = registerViewModel.LastName
            };
            var result =  _userManager.CreateAsync(user, registerViewModel.Password).Result;
            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item.Description);
                }
            }
            return View(registerViewModel);


        }
        #endregion

        #region Login
        //Get ==> return form
        [HttpGet]
        public IActionResult Login() => View();
        //Post ==> submit form
        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);
            //1- find user by email
            //2- if user is not null
            //3- check pasword true or false
            //4- sign in
            //5- check if account is not allowed or locked
            var user = _userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if (user is not null)
            {
                var flag = _userManager.CheckPasswordAsync(user, loginViewModel.Password).Result;
                if (flag)
                {
                    //user with email exist and password is correct
                 var result = _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false).Result;
                    if (result.IsNotAllowed)
                        ModelState.AddModelError("", "Your account is not allowed");
                    if (result.IsLockedOut)
                        ModelState.AddModelError("", "Your account is locked");
                    if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index),"Home");
                }
               
            }
            ModelState.AddModelError("", "Invalid Login");
            return View(loginViewModel);
        }
        #endregion

        #region SignOut
        [HttpGet]
        public new IActionResult SignOut()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }

        #endregion


    }
}
