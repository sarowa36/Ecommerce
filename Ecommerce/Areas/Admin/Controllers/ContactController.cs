using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class ContactController : Controller
{
    private readonly IContactService _contactService;
    private readonly IServiceErrorContainer _errorContainer;

    public ContactController(IContactService contactService, IServiceErrorContainer errorContainer)
    {
        _contactService = contactService;
        _errorContainer = errorContainer;
    }

    public async Task<IActionResult> GetList(int page = 1, int pageSize = 20)
    {
        var (values, count, unreadCount) = await _contactService.GetPagedAsync(page, pageSize);
        return Ok(new { values, count, unreadCount });
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _errorContainer.ExecuteAsync(() => _contactService.MarkAsReadAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _errorContainer.ExecuteAsync(() => _contactService.DeleteAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
