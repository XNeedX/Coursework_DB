using FluentValidation;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Validators;

public class CustomerValidator : AbstractValidator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("ФИО обязательно для заполнения.")
            .MinimumLength(3).WithMessage("ФИО должно быть не короче 3 символов.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обязателен для заполнения.")
            .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Формат телефона неверен. Используйте только цифры и плюс в начале (от 10 до 15 символов).");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Некорректный формат Email-адреса.")
            .When(x => !string.IsNullOrEmpty(x.Email));
    }
}