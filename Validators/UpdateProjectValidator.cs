using FluentValidation;
using TaskFlow.Dtos;

namespace TaskFlow.Validators;

public class UpdateProjectValidator : AbstractValidator<UpdateProjectDto>
{
    public UpdateProjectValidator()
    {
        RuleFor(p => p.Name).NotEmpty().MaximumLength(100);
    }
}
