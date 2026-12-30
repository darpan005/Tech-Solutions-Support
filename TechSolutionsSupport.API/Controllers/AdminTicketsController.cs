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
       [FromQuery] Guid? agentId,
       [FromQuery] int page = 1,
       [FromQuery] int pageSize = 10)
    {
        var tickets = await _ticketService.GetFilteredTicketsAsync(
            search,
            status,
            priority,
            agentId,
            page,
            pageSize);

        return Ok(tickets);
    }

    // Get Unassigned Tickets
    [HttpGet("unassigned")]
    public async Task<IActionResult> GetUnassignedTickets(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        var tickets = await _ticketService.GetUnassignedTicketsAsync(
            page,
            pageSize);

        return Ok(tickets);
    }

    //Admin Get Dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        var dashboard = await _ticketService.GetAdminDashboardDtoAsync();

        return Ok(dashboard);
    }

    //Get Report by status
    [HttpGet("reports/status")]
    public async Task<IActionResult> GetTicketStatusReport()
    {
        var report = await _ticketService.GetTicketStatusReportAsync();

        return Ok(report);
    }

    //Get Report by Priority
    [HttpGet("reports/priority")]
    public async Task<IActionResult> GetTicketPriorityReport()
    {
        var report = await _ticketService.GetTicketPriorityReportAsync();

        return Ok(report);
    }
}
