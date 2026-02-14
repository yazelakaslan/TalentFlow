using System;

namespace Entity.Concrete
{
    public class Applicant
    {
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; } // Name yerine FirstName
        public string? LastName { get; set; }  // Surname yerine LastName
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; } // Phone yerine PhoneNumber
        public string? Position { get; set; }    // YENİ
        public int ExperienceYear { get; set; }  // YENİ (İşte o 0 dönen yer burasıydı)
        public string? EducationLevel { get; set; } // YENİ
        public string? PortfolioUrl { get; set; }   // YENİ
        public string? Notes { get; set; }          // YENİ
        public string? CvPath { get; set; }
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Yeni Başvuru"; // Varsayılan değer
    }
}