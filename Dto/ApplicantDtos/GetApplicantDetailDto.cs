using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto.ApplicantDto
{
    public class GetApplicantDetailDto
    {
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Position { get; set; }
        public int ExperienceYear { get; set; }
        public string? EducationLevel { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? Notes { get; set; }
        public DateTime AppliedDate { get; set; }
        public string? Status { get; set; }
    }
}