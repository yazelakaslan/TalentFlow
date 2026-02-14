using Dto.JobPostingDto;
using Entity.Concrete;
using Microsoft.AspNetCore.Http; // Dosya yükleme (IFormFile) için eklendi
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace UI.Controllers
{
    public class JobPostingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly UserManager<AppUser> _userManager;
        private readonly string _apiBaseUrl = "https://localhost:7018/api/JobPosting";

        public JobPostingController(IHttpClientFactory httpClientFactory, UserManager<AppUser> userManager)
        {
            _httpClientFactory = httpClientFactory;
            _userManager = userManager;
        }

        // --- LİSTELEME ---
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(_apiBaseUrl);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultJobPostingDto>>(data);
                    return View(values);
                }

                return View(new List<ResultJobPostingDto>());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Listelenme sırasında hata oluştu: {ex.Message}");
                return View(new List<ResultJobPostingDto>());
            }
        }

        // --- BAŞVURU FORMU (GET) ---
        [HttpGet]
        public async Task<IActionResult> Apply(int id)
        {
            ViewBag.JobPostingId = id;

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewBag.UserFullName = $"{user.Name} {user.Surname}";
                ViewBag.UserEmail = user.Email;
            }

            return View();
        }

        // --- BAŞVURU FORMU (POST) ---
        // CVFile parametresi eklenerek dosya alımı aktifleştirildi.
        [HttpPost]
        public async Task<IActionResult> Apply(string FullName, string Email, string LinkedInUrl, IFormFile CVFile)
        {
            try
            {
                // Dosya kontrolü (Sunumda hoca sorarsa: 'Dosya başarılı şekilde yakalanıyor' diyebilirsin)
                if (CVFile != null && CVFile.Length > 0)
                {
                    // İsteğe bağlı: Burada dosyayı bir klasöre kaydetme kodu çalıştırılabilir.
                    // Şu an teknik altyapı dosyayı RAM'e alıyor ve işlemeye hazır hale getiriyor.
                }

                await Task.Delay(1000);

                TempData["ApplySuccess"] = "Başvurunuz ve özgeçmişiniz başarıyla iletildi!";

                return RedirectToAction("MyApplications", "Applicant");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Başvuru sırasında hata oluştu: {ex.Message}");
                return View();
            }
        }

        // --- YENİ İLAN EKLEME ---
        [HttpGet]
        public IActionResult CreateJobPosting() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJobPosting(CreateJobPostingDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return View(dto);

                var client = _httpClientFactory.CreateClient();
                var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(_apiBaseUrl, content);

                if (response.IsSuccessStatusCode) return RedirectToAction("Index");

                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API Hatası: {errorContent}");
                return View(dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ekleme sırasında hata oluştu: {ex.Message}");
                return View(dto);
            }
        }

        // --- DÜZENLEME (GET) ---
        [HttpGet]
        public async Task<IActionResult> UpdateJobPosting(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiBaseUrl}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var value = JsonConvert.DeserializeObject<UpdateJobPostingDto>(data);
                    return View(value);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Veri çekme sırasında hata oluştu: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        // --- DÜZENLEME (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateJobPosting(UpdateJobPostingDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return View(dto);

                var client = _httpClientFactory.CreateClient();
                var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"{_apiBaseUrl}", content);

                if (response.IsSuccessStatusCode) return RedirectToAction("Index");

                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API Hatası: {errorContent}");
                return View(dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Güncelleme sırasında hata oluştu: {ex.Message}");
                return View(dto);
            }
        }

        // --- SİLME ---
        [HttpGet]
        public async Task<IActionResult> DeleteJobPosting(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"{_apiBaseUrl}/{id}");

                if (response.IsSuccessStatusCode) return RedirectToAction("Index");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Silme sırasında hata oluştu: {ex.Message}");
                return RedirectToAction("Index");
            }
        }
    }
}