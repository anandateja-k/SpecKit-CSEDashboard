using FluentValidation;

namespace InmarDashboard.Application.Services.Commands.CreateService;

public class CreateServiceCommandValidator : AbstractValidator<CreateServiceCommand>
{
    public CreateServiceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Type is required")
            .Must(x => new[] { "API", "CronJob", "WebApp", "Function" }.Contains(x))
            .WithMessage("Type must be one of: API, CronJob, WebApp, Function");

        RuleFor(x => x.Environment)
            .NotEmpty().WithMessage("Environment is required");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required");
    }
}
