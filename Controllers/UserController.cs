using OurEventSystem.Models;
using OurEventSystem.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static QRCoder.PayloadGenerator;
using System.Diagnostics.Metrics;
using System.IO;
using System.Reflection.Emit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using OurEventSystem.Services;
using DocumentFormat.OpenXml.InkML;

namespace OurEventSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<ApplicationUser> _repository;
        public UserController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, IRepository<ApplicationUser> repository)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _repository = repository;
        }
        [Authorize(Roles = "Admin")]
        public IActionResult ManageUsers()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
        
        public IActionResult Create()
        {

            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fullname, string email, string password, string role)
        {
            var user = new ApplicationUser
            {
                FullName = fullname,
                Email = email,
                UserName = email
            };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Reception");
                TempData["SuccessMessage"] = "the account has been created successfully.";
                return RedirectToAction("Create", "User");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            returnUrl ??= HttpContext.Request.Headers["Referer"].ToString(); // يلتقط آخر صفحة زارها
            TempData["ReturnUrl"] = returnUrl;
            return View();
            //returnUrl ??= Url.Content("~/");
            //ViewData["ReturnUrl"] = returnUrl;
            //return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            //// إذا كان returnUrl فارغًا، تعيين قيمة افتراضية
            //returnUrl ??= Url.Content("~/");

            //ViewData["ReturnUrl"] = returnUrl;

            //if (ModelState.IsValid)
            //{
            //    var user = await _userManager.FindByEmailAsync(model.Email);


            //    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            //    if (result.Succeeded)
            //    {
            //        return RedirectToLocal(returnUrl);
            //    }
            //    else
            //    {
            //        ModelState.AddModelError(string.Empty, "Invalid Email or Password.");
            //        return View(model);
            //    }
            //}
            //return View(model);
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    // استخدم TempData لو returnUrl فاضي
                    returnUrl ??= TempData["ReturnUrl"]?.ToString();
                    return RedirectToLocal(returnUrl);
                }

                ModelState.AddModelError(string.Empty, "Invalid Email or Password.");
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "User");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Attendees()
        {
            //var users = await _userManager.Users.Where(u => u.HasAttended).ToListAsync();
            //return View(users);
            var attendees = await _userManager.Users
            .Where(u => u.HasAttended)
            .Include(u => u.MarkedByUser) // ✅ عشان تجيب اسم اللي سجله
            .ToListAsync();

            return View(attendees);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Receptionists()
        {
            var users = await _userManager.GetUsersInRoleAsync("Reception");
            return View(users);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Guests()
        {
            //int pageSize = 20; // عدد العناصر في كل صفحة
            //var usersInRole = await _userManager.GetUsersInRoleAsync("Guest");
            //var guests = usersInRole.AsQueryable(); // عشان نستخدم LINQ مع Skip وTake
            //var paginatedGuests = await PaginatedList<ApplicationUser>.CreateAsync(guests, page, pageSize);
            //return View(paginatedGuests);
            var users = await _userManager.GetUsersInRoleAsync("Guest");
            return View(users);
        }
        // حذف مستخدم
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
           var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(user, "Reception"))
            {
                var guests = _userManager.Users.Where(u => u.MarkedByUserId == user.Id).ToList();

                foreach (var guest in guests)
                {
                    guest.MarkedByUserId = null;
                    await _userManager.UpdateAsync(guest);  // تحديث وحفظ
                }
            }

            await _userManager.DeleteAsync(user);

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("ManageUsers");
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user); // هيرجع للفيو اللي بيعرض الاسم والإيميل وفورم الباسورد الجديد
        }

        // إعادة تعيين كلمة مرور لمستخدم
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string id, string npassword)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, npassword);

                if (result.Succeeded)
                {
                    TempData["Success"] = $"Password reset for {user.Email}";
                }
                else
                {
                    TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            return RedirectToAction("Receptionists");
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            
            var referer = HttpContext.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer) && Url.IsLocalUrl(referer))
            {
                return Redirect(referer);
            }

            // fallback
            return RedirectToAction("Index", "Home");
        }


        //private IActionResult RedirectToLocal(string returnUrl)
        //{
        //    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        //    {
        //        return Redirect(returnUrl);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Index", "Home");
        //    }
        //}

    }
}