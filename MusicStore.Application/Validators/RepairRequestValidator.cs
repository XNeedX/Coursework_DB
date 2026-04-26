using FluentValidation;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Validators;

public class RepairRequestValidator : AbstractValidator<RepairRequest>
{
    public RepairRequestValidator()
    {
        RuleFor(x => x.IssueDescription)
            .NotEmpty().WithMessage("Описание поломки обязательно для заполнения.")
            .Must(desc => !string.IsNullOrWhiteSpace(desc) && desc.Trim().Length > 5)
            .WithMessage("Описание поломки должно содержать минимум 6 значащих символов (не считая пробелов).");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("Необходимо выбрать клиента из списка.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Необходимо назначить мастера.");
    }
}