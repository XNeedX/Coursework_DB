using FluentValidation;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Validators;

public class EmployeeValidator : AbstractValidator<Employee>
{
    public EmployeeValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("ФИО обязательно для заполнения.")
            .MinimumLength(3).WithMessage("ФИО должно быть не короче 3 символов.")
            .Matches(@"^[а-яА-ЯёЁa-zA-Z\s\-]+$").WithMessage("ФИО может содержать только буквы, пробелы и дефисы.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обязателен для заполнения.")
            .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Формат телефона неверен. Используйте только цифры и плюс в начале (от 10 до 15 символов).");

        RuleFor(x => x.PassportData)
            .NotEmpty().WithMessage("Паспортные данные обязательны для заполнения.")
            .Matches(@"^[0-9]{4} [0-9]{6}$").WithMessage("Формат паспорта должен быть '1234 567890' (4 цифры, пробел, 6 цифр).");

        RuleFor(x => x.PositionId)
            .GreaterThan(0).WithMessage("Необходимо выбрать должность сотрудника.");
    }
}