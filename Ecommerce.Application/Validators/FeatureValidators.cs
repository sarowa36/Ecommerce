using Ecommerce.Application.DTOs.Contact;
using Ecommerce.Application.DTOs.Questions;
using Ecommerce.Application.DTOs.Reviews;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateProductReviewDTOValidator : AbstractValidator<CreateProductReviewDTO>
{
    public CreateProductReviewDTOValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 5 and <= 1000)
            .WithMessage("Review comment must be between 5 and 1000 characters.");
    }
}

public class CreateProductQuestionDTOValidator : AbstractValidator<CreateProductQuestionDTO>
{
    public CreateProductQuestionDTOValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.QuestionText)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 10 and <= 500)
            .WithMessage("Question must be between 10 and 500 characters.");
    }
}

public class AnswerProductQuestionDTOValidator : AbstractValidator<AnswerProductQuestionDTO>
{
    public AnswerProductQuestionDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.AnswerText)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 1000)
            .WithMessage("Answer must be between 3 and 1000 characters.");
    }
}

public class CreateContactMessageDTOValidator : AbstractValidator<CreateContactMessageDTO>
{
    public CreateContactMessageDTOValidator()
    {
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 50)
            .WithMessage("First name must be between 2 and 50 characters.");
        RuleFor(x => x.Surname)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 50)
            .WithMessage("Last name must be between 2 and 50 characters.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Subject)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 120)
            .WithMessage("Subject must be between 3 and 120 characters.");
        RuleFor(x => x.Message)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 10 and <= 2000)
            .WithMessage("Message must be between 10 and 2000 characters.");
    }
}
