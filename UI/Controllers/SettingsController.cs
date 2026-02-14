using Entity.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace UI.Controllers
{
    [Authorize] // Temel kilit: Giriş yapmayan hiç kimse bu sınıfa dokunamaz.
    public class SettingsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public SettingsController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // --- BİLDİRİMLER: Sadece İK (Admin) Erişebilir ---
        [Authorize(Roles = "Admin")]
        public IActionResult Notifications()
        {
            ViewBag.AdminName = "Yazel Akaslan";
            return View();
        }

        // --- AJAX METODU: Sadece İK (Admin) Erişebilir ---
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult MarkAllAsRead()
        {
            try
            {
                // Burada normalde veritabanındaki bildirimler güncellenir.
                return Json(new { success = true, message = "Tüm bildirimler okundu sayıldı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // --- GENEL AYARLAR (Profilim): Hem İK Hem Aday Erişebilir ---
        public IActionResult Index()
        {
            ViewBag.AdminName = "Yazel Akaslan";
            return View();
        }

        // --- PROFİL DETAYLARI: Hem İK Hem Aday Erişebilir ---
        public IActionResult ProfileDetails()
        {
            ViewBag.AdminName = "Yazel Akaslan";
            return View();
        }

        // --- PROFİL GÜNCELLEME MOTORU: Hem İK Hem Aday Erişebilir ---
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string fullName, string phoneNumber, string email)
        {
            // 1. Giriş yapan kullanıcıyı veritabanından çekiyoruz
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            // 2. İsim ve Soyismi fullName içinden parçalıyoruz (Profesyonel Mantık)
            if (!string.IsNullOrEmpty(fullName))
            {
                var nameParts = fullName.Trim().Split(' ');
                user.Name = nameParts[0];
                user.Surname = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";
            }

            // 3. Diğer alanları güncelliyoruz
            user.PhoneNumber = phoneNumber;
            user.Email = email;

            // 4. Veritabanına kalıcı olarak mühürlüyoruz
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // 5. ÇOK KRİTİK: Çerezdeki (tarayıcıdaki) ismi anında tazeliyoruz.
                // Bu sayede sağ üstteki isim sayfayı yenilemeden güncellenir.
                await _signInManager.RefreshSignInAsync(user);

                TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi!";
            }
            else
            {
                TempData["ErrorMessage"] = "Güncelleme sırasında bir hata oluştu: " +
                                           string.Join(", ", result.Errors.Select(e => e.Description));
            }

            // Sayfayı yenileyerek sonucu gösteriyoruz
            return RedirectToAction("ProfileDetails");
        }

        // --- ŞİFRE DEĞİŞTİRME SAYFASI (GET): Hem İK Hem Aday Erişebilir ---
        public IActionResult ChangePassword()
        {
            ViewBag.AdminName = "Yazel Akaslan";
            return View();
        }

        // --- ŞİFRE GÜNCELLEME MOTORU (POST): Hem İK Hem Aday Erişebilir ---
        [HttpPost]
        public async Task<IActionResult> UpdatePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            // 1. Şifre uyuşmazlık kontrolü
            if (NewPassword != ConfirmPassword)
            {
                TempData["ErrorMessage"] = "Yeni şifreler birbiriyle uyuşmuyor!";
                return View("ChangePassword");
            }

            // 2. Mevcut kullanıcıyı çek
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            // 3. Şifre değiştirme operasyonu
            var result = await _userManager.ChangePasswordAsync(user, CurrentPassword, NewPassword);

            if (result.Succeeded)
            {
                // Şifre değişince sistem seni otomatik atar, bunu engellemek için oturumu tazeliyoruz
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi!";
                return RedirectToAction("Index", "Home");
            }

            // Hata varsa mesajları topla
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            TempData["ErrorMessage"] = "Mevcut şifreniz hatalı veya yeni şifre kriterlere uymuyor!";
            return View("ChangePassword");
        }

        // --- DESTEK SAYFASI: Herkes Erişebilir ---
        [AllowAnonymous]
        public IActionResult Support()
        {
            ViewBag.AdminName = "Yazel Akaslan";
            return View();
        }
    }
}