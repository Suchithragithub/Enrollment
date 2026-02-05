using FluentValidation;
using EnrollmentApi.Application.Models;

namespace EnrollmentApi.Application.Validators
{
    /// <summary>
    /// FluentValidation rules for EnrollmentRequest DTO.
    /// </summary>
    public class EnrollmentRequestValidator : AbstractValidator<EnrollmentRequest>
    {
        public EnrollmentRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .Must(BeAtLeast18YearsOld).WithMessage("Applicant must be at least 18 years old.");

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("State is required.")
                .Must(state => state != "AA").WithMessage("State 'AA' is not allowed.");
        }

        private bool BeAtLeast18YearsOld(DateTime dateOfBirth)
        {
            var age = (int)((DateTime.UtcNow - dateOfBirth).TotalDays / 365.25);
            return age >= 18;
        }
    }
}