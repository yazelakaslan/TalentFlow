using Entity.Concrete;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete
{
    // IdentityDbContext'i senin sınıflarınla (AppUser, AppRole) ve ID tipinle (int) eşleştiriyoruz.
    // Bu dokunuş, Program.cs ve AuthController arasındaki tüm hata zincirini çözer.
    public class Context : IdentityDbContext<AppUser, AppRole, int>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Bağlantı dizini aynen korunuyor.
            optionsBuilder.UseSqlServer("server=.;database=TalentFlowDb;integrated security=true;TrustServerCertificate=True;");
        }

        // Mevcut iş tabloların korunuyor.
        public DbSet<Applicant>? Applicants { get; set; }
        public DbSet<JobPosting>? JobPostings { get; set; }
    }
}