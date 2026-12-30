using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/agent/tickets")]
[Authorize(Roles = "Agent")]
public class AgentTicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public AgentTicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // Get Tickets Assigned to Agent
    [HttpGet("my-tickets")]
    public async Task<IActionResult> GetMyAssignedTickets(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var agentId))
        {
            return Unauthorized();
        }

        var tickets = await _ticketService.GetAssignedTicketsAsync(
            agentId,
            page,
            pageSize);

        return Ok(tickets);
    }


    //Agent Get Ticket By Id
    [HttpGet("{ticketId:guid}")]
    public async Task<IActionResult> GetTicketById(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var agentId))
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.GetAssignedTicketByIdAsync(
            ticketId,
            agentId
        );

        if (ticket == null)
        {
            return NotFound(new
            {
                message = "Ticket not found or not assigned to you."
            });
        }

        return Ok(ticket);
    }


    //Agent Update Ticket Status
    [HttpPatch("{ticketid:guid}/status")]
    public async Task<IActionResult> UpdateTicketStatus(Guid ticketId, UpdateTicketStatusDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var agentId))
        {
            return Unauthorized();
        }

        var isUpdated = await _ticketService.UpdateTicketStatusAsync(ticketId, agentId, dto.Status);
        if (!isUpdated)
        {
            return NotFound(new
            {
                Message = "Ticket Not found or not assigned to agent"
            });
        }

        return Ok(new
        {
            Message = "Ticket status is Updated."
        });
    }


    //Agent Resolve Ticket
    [HttpPatch("{ticketId:guid}/resolve")]
    public async Task<IActionResult> ResolveTicket(Guid ticketId, ResolvedTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var agentId))
        {
            return Unauthorized();
        }

        var isResolved = await _ticketService.ResolveTicketAsync(ticketId, agentId, dto.ResolutionMessage);
        if (!isResolved)
        {
            return NotFound(new
            {
                message = "Ticket Not Found or cannot be resolved"
            });
        }

        return Ok(new
        {
            message = "Ticket resolved"
        });
    }


    //Agent Take Note from Ticket
    [HttpPost("{ticketId:guid}/notes")]
    public async Task<IActionResult> AddInternalNote(
    Guid ticketId,
    AddInternalNoteDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var agentId))
        {
            return Unauthorized();
        }

        var isAdded = await _ticketService.AddInternalNoteAsync(
            ticketId,
            agentId,
            dto.Note
        );

        if (!isAdded)
        {
            return NotFound(new
            {
                message = "Ticket not found or not assigned to you."
            });
        }

        return Ok(new
        {
            message = "Internal note added successfully!"
        });
    }

    //Agent Get Dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetAgentDashboard()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var dashboard = await _ticketService.GetAgentDashboardAsync(userId);

        return Ok(dashboard);
    }
}