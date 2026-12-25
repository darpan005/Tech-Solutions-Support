using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/history")]
[Authorize]
public class TicketHistoryController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketHistoryController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTicketHistory(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Unauthorized();
        }

        var history = await _ticketService.GetTicketHistoryAsync(
            ticketId,
            Guid.Parse(userId)
        );

        var response = history.Select(h => new TicketHistoryResponseDto
        {
            Id = h.Id,
            UserId = h.UserId,
            Action = h.Action,
            OldValue = h.OldValue,
            NewValue = h.NewValue,
            CreatedAt = h.CreatedAt
        }).ToList();

        return Ok(response);
    }
}