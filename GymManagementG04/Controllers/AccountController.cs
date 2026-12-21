using GymManagementG04.EmailHelprs;
using GymManagementG04.Entitys.Identitys;
using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementG04.Controllers
{
    public class AccountController:Controller 
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailService mailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser>  signInManager,IMailService mailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailService = mailService;
        }
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost,AllowAnonymous,ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if(!ModelState.IsValid)return View(login);
           var user= await userManager.FindByEmailAsync(login.Email);
            if(user is not null)
            {
               var result =await signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe,true);
                if(result.Succeeded)return RedirectToAction("Index", "Home");

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked    try againg later");
                    return View(login);

                }
            }
            ModelState.AddModelError(string.Empty, "InValid Email or Password");
            return View(login);
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet,AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel forget)
        {
            if(!ModelState.IsValid) return View(forget);

           var user = await userManager.FindByEmailAsync(forget.Email);
            if(user is not null)
            {
                var token=await userManager.GeneratePasswordResetTokenAsync(user);

               var resetlink= Url.Action("ResetPassword","Account",new {email = user.Email,token= "token" },Request.Scheme);

                 await mailService.SendEmailAsync(new EmailHelprs.Email()
                {
                    To = forget.Email,
                    Subject = "Reset Your password",
                    Body = EmailTemplates.ResetPassword(user.UserName, resetlink)

                });
            }


            return RedirectToAction("CheckYourInbox");
        }
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string email ,string token)
        {
            return View();
        }
    }
}
