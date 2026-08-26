using FluentValidation;
using Notification.Application.DTOs;

namespace Notification.Application.Validators;

public class CreateNotificationValidator : AbstractValidator<CreateNotificationDto>
{
    public CreateNotificationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("شناسه کاربر الزامی است.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان اعلان الزامی است.")
            .MaximumLength(200).WithMessage("عنوان اعلان نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("پیام اعلان الزامی است.")
            .MaximumLength(1000).WithMessage("پیام اعلان نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.");
    }
}
