using FluentValidation;

namespace SurveyHustler.Application.Features.Sessions.Create
{
    internal sealed class CreateSessionCommandValidator : AbstractValidator<CreateSessionCommand>
    {
        public CreateSessionCommandValidator()
        {
            RuleFor(c => c.Name).NotEmpty().MaximumLength(15);
            RuleFor(c => c.Description).MaximumLength(255);
        }
    }
}
