using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shop_Car.Models;
using Shop_Car.Models.ViewModels;

namespace Shop_Car.Controllers
{
	public class AccountController : Controller
	{
		private UserManager<AppUserModel> _userManage;
		private SignInManager<AppUserModel> _signInManager;

		public	AccountController(SignInManager<AppUserModel> signInManager, UserManager<AppUserModel> userManager)
		{
			_signInManager = signInManager;
			_userManage = userManager; 
		}

		public IActionResult Login(string returnUrl) 
		{
			return View(new LoginViewModel { ReturnUrl = returnUrl});
		}

		[HttpPost]
		public async Task<IActionResult> Login(LoginViewModel loginVM)
		{
			if (ModelState.IsValid)
			{
				Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(loginVM.UserName, loginVM.Password, false, false);
				if(result.Succeeded) { 
					return Redirect(loginVM.ReturnUrl ?? "/Home");	
				}
				ModelState.AddModelError("", "Tài khoản hoặc mật khẩu không đúng");
			}
			return View(loginVM);
		}


		public IActionResult Create()
		{
			return View();
		}
		[HttpPost]
        public async Task<IActionResult> Create(UserModel user)
		{
			if (ModelState.IsValid)
			{
				AppUserModel newUser = new AppUserModel { UserName = user.UserName, Email = user.Email };
				IdentityResult result = await _userManage.CreateAsync(newUser, user.Password);
				if (result.Succeeded)
				{
					TempData["success"] = "Tạo mới người dùng thành công.";
					return Redirect("/Account/Login");
				}
				foreach(IdentityError error in result.Errors)
				{
					ModelState.AddModelError("", error.Description);
				}
			}
			return View();
		}

		public async Task<IActionResult> Logout (string returnUrl = "/")
		{
			await _signInManager.SignOutAsync();
			return Redirect(returnUrl);
		}

	}
	
}
