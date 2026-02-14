using System;

namespace Dto.JobPostingDto
{
    public class ResultJobPostingDto
    {
        public int JobPostingId { get; set; }
        public string? Title { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
    }
}