using FluentValidation;
using TaskFlow.Dtos;

namespace TaskFlow.Validators;

public class UpdateTaskValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskValidator()
    {
        RuleFor(t => t.Title).NotEmpty().MaximumLength(100);
        RuleFor(t => t.Description).MaximumLength(1000);
        RuleFor(t => t.Deadline).GreaterThan(_ => DateTime.UtcNow);
        RuleFor(t => t.ProjectId).GreaterThanOrEqualTo(1);
    }
}
