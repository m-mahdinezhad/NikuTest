using FluentValidation;
using Identity.Application.DTOs;

namespace Identity.Application.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("وارد کردن نام و نام خانوادگی الزامی است.")
            .MaximumLength(150).WithMessage("نام نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Mobile)
            .NotEmpty().WithMessage("شماره موبایل الزامی است.")
            .Matches(@"^09\d{9}$").WithMessage("فرمت شماره موبایل نامعتبر است (باید ۱۱ رقم بوده و با ۰۹ شروع شود).");
    }
}
