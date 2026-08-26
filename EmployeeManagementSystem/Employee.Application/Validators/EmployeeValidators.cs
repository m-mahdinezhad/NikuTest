using FluentValidation;
using Employee.Application.DTOs;

namespace Employee.Application.Validators;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("شناسه کاربر الزامی است.");

        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("نام دپارتمان نمی‌تواند خالی باشد.")
            .MaximumLength(100).WithMessage("نام دپارتمان نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("عنوان شغلی الزامی است.")
            .MaximumLength(100).WithMessage("عنوان شغلی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.EmploymentDate)
            .NotEmpty().WithMessage("تاریخ استخدام الزامی است.");
    }
}

public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeDto>
{
    public UpdateEmployeeValidator()
    {
        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("نام دپارتمان نمی‌تواند خالی باشد.")
            .MaximumLength(100).WithMessage("نام دپارتمان نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("عنوان شغلی الزامی است.")
            .MaximumLength(100).WithMessage("عنوان شغلی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.EmploymentDate)
            .NotEmpty().WithMessage("تاریخ استخدام الزامی است.");
    }
}

public class UpdatePreferencesValidator : AbstractValidator<UpdatePreferencesDto>
{
    public UpdatePreferencesValidator()
    {
        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("زبان الزامی است.")
            .MaximumLength(10).WithMessage("کد زبان نمی‌تواند بیشتر از ۱۰ کاراکتر باشد.");

        RuleFor(x => x.Theme)
            .NotEmpty().WithMessage("پوسته الزامی است.")
            .MaximumLength(20).WithMessage("نام پوسته نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");
    }
}
