using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSolutionsSupport.API.DTos;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;
using System.Security.Claims;


namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/admin/tickets")]
[Authorize(Roles = "Admin")]
public class AdminTicketController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public AdminTicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPut("{ticketId:guid}/assign")]
    public async Task<IActionResult> AssignTicket(Guid ticketId, AssignTicketDto dto)
    {
        if (dto.AgentId == Guid.Empty)
        {
            return BadRequest(new
            {
                Message = "Valid Agent is Required"
            });
        }

        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (adminId == null)
        {
            return Unauthorized();
        }

        var isAssigned = await _ticketService.AssignTicketAsync(ticketId, dto.AgentId, Guid.Parse(adminId));

        if (!isAssigned)
        {
            return NotFound(new
            {
                Message = "Ticket or Active agent is not Found"
            });
        }

        return Ok(new
        {
            Message = "Ticket Assigned Successfully"
        });
    }

    //Admin Get All Tickets
    [HttpGet]
    public async Task<IActionResult> GetAllTickets(
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] Guid? agentId
            )
    {
        var tickets = await _ticketService.GetFilteredTicketsAsync(search, status, priority, agentId);

        return Ok(tickets);
    }

    // Get Unassigned Tickets
    [HttpGet("unassigned")]
    public async Task<IActionResult> GetUnassignedTickets()
    {
        var tickets = await _ticketService.GetUnassignedTicketsAsync();

        return Ok(tickets);
    }
}
