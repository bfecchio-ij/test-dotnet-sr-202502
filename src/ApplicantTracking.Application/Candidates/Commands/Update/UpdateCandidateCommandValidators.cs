using ApplicantTracking.Application.Candidates.Commands.Update;
using FluentValidation;

namespace ApplicantTracking.Application.Commands.Update;

public sealed class UpdateCandidateCommandValidator : AbstractValidator<UpdateCandidateCommand>
{
    public UpdateCandidateCommandValidator()
    {
        RuleFor(x => x.Candidate.Name)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(x => x.Candidate.Surname)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Candidate.Email)
            .NotEmpty()
            .MaximumLength(250)
            .EmailAddress();
    }
}

