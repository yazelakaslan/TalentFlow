using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantController : ControllerBase
    {
        private readonly IApplicantService _applicantService;

        public ApplicantController(IApplicantService applicantService)
        {
            _applicantService = applicantService;
        }

        [HttpGet]
        public IActionResult ApplicantList()
        {
            var values = _applicantService.TGetList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult AddApplicant(Applicant applicant)
        {
            _applicantService.TInsert(applicant);
            return Ok("Aday başarıyla kaydedildi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteApplicant(int id)
        {
            var value = _applicantService.TGetById(id);
            if (value == null) return NotFound("Aday bulunamadı.");
            _applicantService.TDelete(value);
            return Ok("Aday başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetApplicant(int id)
        {
            var value = _applicantService.TGetById(id);
            return Ok(value);
        }

        [HttpPut]
        public IActionResult UpdateApplicant(Applicant applicant)
        {
            _applicantService.TUpdate(applicant);
            return Ok("Aday bilgileri güncellendi.");
        }
    }
}