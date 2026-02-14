using Entity.Concrete;
using FluentValidation;

namespace Business.ValidationRules
{
    public class ApplicantValidator : AbstractValidator<Applicant>
    {
        public ApplicantValidator()
        {
            // Name yerine FirstName
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Aday adı boş geçilemez.");

            // Surname yerine LastName
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Aday soyadı boş geçilemez.");

            // Phone yerine PhoneNumber
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon numarası gereklidir.");

            // İstersen yeni alanlar için de kural ekleyebilirsin:
            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta giriniz.");
        }
    }
}