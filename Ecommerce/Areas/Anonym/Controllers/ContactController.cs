using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Contact;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class ContactController : Controller
{
    private readonly IContactService _contactService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateContactMessageDTO> _validator;

    public ContactController(
        IContactService contactService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateContactMessageDTO> validator)
    {
        _contactService = contactService;
        _errorContainer = errorContainer;
        _validator = validator;
    }

    [HttpPost]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("contact")]
    public async Task<IActionResult> Send(CreateContactMessageDTO model)
    {
        _errorContainer.BindValidation(await _validator.ValidateAsync(model));
        await _errorContainer.ExecuteAsync(() => _contactService.SendAsync(model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
