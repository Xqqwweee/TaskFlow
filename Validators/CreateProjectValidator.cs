using FluentValidation;
using TaskFlow.Dtos;

namespace TaskFlow.Validators;

public class CreateProjectValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectValidator()
    {
        RuleFor(p => p.Name).NotEmpty().MaximumLength(100);
    }
}
