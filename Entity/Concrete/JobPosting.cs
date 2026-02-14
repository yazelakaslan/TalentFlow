using System;
using System.Collections.Generic;

namespace Entity.Concrete
{
    public class JobPosting
    {
        public int JobPostingId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }
        public decimal Salary { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}