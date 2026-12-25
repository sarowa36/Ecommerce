using Ecommerce.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

[NonController]
public class EmailController : Controller
{
    private readonly IOrderService _orderService;

    public EmailController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult ConfirmationEmail(string token, string userId)
    {
        ViewData["token"] = token;
        ViewData["userId"] = userId;
        return View();
    }

    public async Task<IActionResult> OrderEmail(int id)
    {
        return View(await _orderService.GetOrderAsync(id));
    }

    public IActionResult ResetPasswordEmail(string token, string userId)
    {
        ViewData["token"] = token;
        ViewData["userId"] = userId;
        return View();
    }
}
