using FluentValidation;
using TaskFlow.Dtos;

namespace TaskFlow.Validators;

public class TaskQueryParametersValidator : AbstractValidator<TaskQueryParameters>
{
    public TaskQueryParametersValidator()
    {
        RuleFor(t => t.Page).GreaterThanOrEqualTo(1);
        RuleFor(t => t.PageSize).InclusiveBetween(1, 50);
        RuleFor(t => t.SortBy).MaximumLength(30);
    }
}
