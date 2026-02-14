namespace Dto.ApplicantDto
{
    public class ApplicantListDto
    {
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Position { get; set; }
        public int ExperienceYear { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EducationLevel { get; set; }

        // Hatanın çözümü tam olarak bu satır:
        public string? Status { get; set; }
    }
}