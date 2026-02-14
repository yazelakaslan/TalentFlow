using Entity.Concrete;
using FluentValidation;

namespace Business.ValidationRules
{
    public class JobPostingValidator : AbstractValidator<JobPosting>
    {
        public JobPostingValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("İlan başlığı boş geçilemez.");
            RuleFor(x => x.Description).MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.");
            RuleFor(x => x.Company).NotEmpty().WithMessage("Şirket bilgisi boş geçilemez.");
            RuleFor(x => x.Salary).GreaterThan(0).WithMessage("Maaş 0'dan büyük olmalıdır.");
        }
    }
}