using Entity.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return View();

            // Kullanıcıyı veritabanında buluyoruz
            var user = await _userManager.FindByNameAsync(username);

            if (user != null)
            {
                // Şifre kontrolü ve giriş işlemi
                var result = await _signInManager.PasswordSignInAsync(user, password, false, false);

                if (result.Succeeded)
                {
                    // --- ROL BAZLI YÖNLENDİRME MÜHÜRLEMESİ ---
                    var roles = await _userManager.GetRolesAsync(user);

                    if (roles.Contains("Admin"))
                    {
                        // İK (Admin) ise Dashboard/İstatistik sayfasına gider
                        return RedirectToAction("Index", "Home");
                    }

                    // Aday ise doğrudan İş İlanları listesine gider
                    // (Senin yapına göre JobPosting/Index en doğru Dashboard'dur)
                    return RedirectToAction("Index", "JobPosting");
                }
            }

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string firstName, string lastName, string username, string email, string password)
        {
            var user = new AppUser
            {
                Name = firstName,
                Surname = lastName,
                Email = email,
                UserName = username
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Candidate");

                TempData["RegistrationSuccess"] = "Kaydınız başarıyla oluşturuldu! Giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Auth");
        }
    }
}