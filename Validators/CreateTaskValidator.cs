using FluentValidation;
using TaskFlow.Dtos;

namespace TaskFlow.Validators;

public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskValidator()
    {
        RuleFor(t => t.Title).NotEmpty().MaximumLength(100);
        RuleFor(t => t.Description).MaximumLength(1000);
        RuleFor(t => t.ProjectId).GreaterThanOrEqualTo(1);
        RuleFor(t => t.Deadline).GreaterThan(_ => DateTime.UtcNow);
    }
}
