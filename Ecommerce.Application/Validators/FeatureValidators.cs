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
        RuleFor(x => x.Comment).NotEmpty().MinimumLength(5).MaximumLength(1000);
    }
}

public class CreateProductQuestionDTOValidator : AbstractValidator<CreateProductQuestionDTO>
{
    public CreateProductQuestionDTOValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.QuestionText).NotEmpty().MinimumLength(10).MaximumLength(500);
    }
}

public class AnswerProductQuestionDTOValidator : AbstractValidator<AnswerProductQuestionDTO>
{
    public AnswerProductQuestionDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.AnswerText).NotEmpty().MinimumLength(3).MaximumLength(1000);
    }
}

public class CreateContactMessageDTOValidator : AbstractValidator<CreateContactMessageDTO>
{
    public CreateContactMessageDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(50);
        RuleFor(x => x.Surname).NotEmpty().MinimumLength(2).MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Subject).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Message).NotEmpty().MinimumLength(10).MaximumLength(2000);
    }
}
