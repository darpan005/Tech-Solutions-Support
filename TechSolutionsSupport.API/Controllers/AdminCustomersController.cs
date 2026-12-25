using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/admin/customers")]
[Authorize(Roles = "Admin")]
public class AdminCustomersController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public AdminCustomersController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _ticketService.GetAllCustomersAsync();

        return Ok(customers);
    }
}