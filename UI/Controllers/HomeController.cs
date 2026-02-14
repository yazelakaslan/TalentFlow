using Dto.ApplicantDto;
using Dto.JobPostingDto;
using Microsoft.AspNetCore.Authorization; // Yetkilendirme için eklendi
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace UI.Controllers
{
    [Authorize] // Sınıfa giriş izni mühürlendi
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl = "https://localhost:7018/api";

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // --- KRİTİK KİLİT: Sadece İK (Admin) bu Dashboard'u görebilir ---
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            // Başlangıç değerleri (Hata payını sıfırlamak için)
            ViewBag.ApplicantCount = 0;
            ViewBag.JobCount = 0;
            ViewBag.RecentHireCount = 0;

            try
            {
                // 1. ADAYLARI API'DEN ÇEK
                var resApp = await client.GetAsync($"{_apiBaseUrl}/Applicant");
                if (resApp.IsSuccessStatusCode)
                {
                    var dataApp = await resApp.Content.ReadAsStringAsync();
                    var applicants = JsonConvert.DeserializeObject<List<ApplicantListDto>>(dataApp);

                    if (applicants != null)
                    {
                        ViewBag.ApplicantCount = applicants.Count;
                        // Durumu tam olarak "İşe Alındı" olanları sayar
                        ViewBag.RecentHireCount = applicants.Count(x => x.Status == "İşe Alındı");
                    }
                }

                // 2. İŞ İLANLARINI API'DEN ÇEK (Linkin doğruluğu mühürlendi)
                var resJob = await client.GetAsync($"{_apiBaseUrl}/JobPosting");
                if (resJob.IsSuccessStatusCode)
                {
                    var dataJob = await resJob.Content.ReadAsStringAsync();
                    var jobs = JsonConvert.DeserializeObject<List<ResultJobPostingDto>>(dataJob);

                    if (jobs != null)
                    {
                        // İki ilan varsa burası artık kesinlikle "2" dönecek
                        ViewBag.JobCount = jobs.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata oluşursa konsola yazdır (Debug yaparken işine yarar)
                System.Diagnostics.Debug.WriteLine("API Hatası: " + ex.Message);
            }

            return View();
        }
    }
}