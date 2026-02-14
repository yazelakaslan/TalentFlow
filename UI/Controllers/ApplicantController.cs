using Dto.ApplicantDto;
using Dto.JobPostingDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace UI.Controllers
{
    public class ApplicantController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl = "https://localhost:7018/api/Applicant";
        private readonly string _jobApiUrl = "https://localhost:7018/api/JobPosting";

        public ApplicantController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> JobPortal()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(_jobApiUrl);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultJobPostingDto>>(data);
                ViewBag.ApplicantName = "Yazel Akaslan";
                return View(values);
            }
            return View(new List<ResultJobPostingDto>());
        }

        [HttpGet]
        public async Task<IActionResult> MyApplications()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(_jobApiUrl);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultJobPostingDto>>(data);
                ViewBag.ApplicantName = "Yazel Akaslan";
                return View(values);
            }

            return View(new List<ResultJobPostingDto>());
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(_apiBaseUrl);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ApplicantListDto>>(data);
                return View(values);
            }
            return View(new List<ApplicantListDto>());
        }

        [HttpGet("/Applicant/ApplicantDetails/{id}")]
        public async Task<IActionResult> ApplicantDetails(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetApplicantDetailDto>(data);
                ViewBag.AdminName = "Yazel Akaslan";
                return View(value);
            }
            return RedirectToAction("Index");
        }

        // --- DURUM GÜNCELLEME (İŞE AL / REDDET) ---
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync($"{_apiBaseUrl}/UpdateStatus?id={id}&status={status}", null);

            if (response.IsSuccessStatusCode)
            {
                // Profesyonel Yönlendirme: Aynı sayfada kalma sorunu çözüldü.
                TempData["AlertMessage"] = $"{status} işlemi başarıyla mühürlendi.";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        // --- MÜLAKAT PLANLAMA (YENİ SAYFAYI AÇAR) ---
        [HttpGet("/Applicant/PlanInterview/{id}")]
        public async Task<IActionResult> PlanInterview(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetApplicantDetailDto>(data);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        // --- MÜLAKAT KAYDETME ---
        [HttpPost]
        public async Task<IActionResult> PlanInterview(int id, DateTime interviewDate, string interviewType)
        {
            var client = _httpClientFactory.CreateClient();
            await client.PostAsync($"{_apiBaseUrl}/UpdateStatus?id={id}&status=Mülakat Bekliyor", null);

            // BURASI ÇOK ÖNEMLİ: RedirectToAction seni Index'e (Aday Listesi) atar.
            return RedirectToAction("Index");
        }

        // --- İŞE ALIM ONAY SAYFASI (YENİ EKLENEN GET) ---
        [HttpGet("/Applicant/HireApplicant/{id}")]
        public async Task<IActionResult> HireApplicant(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetApplicantDetailDto>(data);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        // --- İŞE ALIM SÜRECİNİ TAMAMLA (YENİ EKLENEN POST) ---
        [HttpPost]
        public async Task<IActionResult> HireApplicant(int id, DateTime startDate, string department, string salary)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync($"{_apiBaseUrl}/UpdateStatus?id={id}&status=İşe Alındı", null);

            if (response.IsSuccessStatusCode)
            {
                // Profesyonel Yönlendirme: İşe alım sonrası ana listeye konfetiyle döner.
                TempData["AlertMessage"] = "İşe Alındı";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CreateApplicant() => View();

        [HttpPost]
        public async Task<IActionResult> CreateApplicant(CreateApplicantDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_apiBaseUrl, content);

            return response.IsSuccessStatusCode ? RedirectToAction("Index") : View(dto);
        }

        [HttpGet("/Applicant/UpdateApplicant/{id}")]
        public async Task<IActionResult> UpdateApplicant(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateApplicantDto>(data);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicant(UpdateApplicantDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await client.PutAsync(_apiBaseUrl, content);

            return response.IsSuccessStatusCode ? RedirectToAction("Index") : View(dto);
        }

        [HttpGet("/Applicant/DeleteApplicant/{id}")]
        public async Task<IActionResult> DeleteApplicant(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["AlertMessage"] = "Aday kaydı kalıcı olarak silindi.";
            }
            return RedirectToAction("Index");
        }
    }
}