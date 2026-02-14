using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobPostingController : ControllerBase
    {
        private readonly IJobPostingService _jobPostingService;

        public JobPostingController(IJobPostingService jobPostingService)
        {
            _jobPostingService = jobPostingService;
        }

        [HttpGet]
        public IActionResult JobPostingList()
        {
            var values = _jobPostingService.TGetList();
            return Ok(values);
        }

        [HttpGet("{id}")]
        public IActionResult JobPostingList(int id)
        {
            var value = _jobPostingService.TGetById(id);
            return Ok(value);
        }

        [HttpPost]
        public IActionResult AddJobPosting(JobPosting jobPosting)
        {
            _jobPostingService.TInsert(jobPosting);
            return Ok("İş ilanı başarıyla oluşturuldu.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteJobPosting(int id)
        {
            var value = _jobPostingService.TGetById(id);
            if (value == null) return NotFound("İlan bulunamadı.");
            _jobPostingService.TDelete(value);
            return Ok("İş ilanı silindi.");
        }

        [HttpPut]
        public IActionResult UpdateJobPosting(JobPosting jobPosting)
        {
            _jobPostingService.TUpdate(jobPosting);
            return Ok("İş ilanı başarıyla güncellendi.");
        }
    }
}