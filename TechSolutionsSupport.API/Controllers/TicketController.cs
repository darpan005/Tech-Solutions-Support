using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    //Customet create Ticket
    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.CreateTicketAsync(dto, Guid.Parse(userId));

        return Ok(new
        {
            Message = "Ticket created successfully",
            TicketId = ticket.Id
        });
    }

    //Get all ticket
    [HttpGet("my-tickets")]
    public async Task<IActionResult> GetMyTickets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var tickets = await _ticketService.GetMyTicketsAsync(Guid.Parse(userId));

        return Ok(tickets);
    }


    //Get Ticket By Id
    [HttpGet("{ticketId:guid}")]
    public async Task<IActionResult> GetTicketById(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.GetTicketByIdAsync(ticketId, Guid.Parse(userId));
        if (ticket == null)
        {
            return NotFound(new
            {
                Message = "Ticket Not Found"
            });
        }

        return Ok(ticket);
    }

    //Update Ticket
    [HttpPut("{ticketId:guid}")]
    public async Task<IActionResult> UpdateTicket(Guid ticketId, UpdateTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.UpdateTicketAsync(
     ticketId,
     dto,
     Guid.Parse(userId)
 );
        if (ticket == null)
        {
            return NotFound(new
            {
                Message = "Ticket Not Found."
            });
        }

        return Ok(new
        {
            Message = "Ticket Updated SuccessFully."
        });
    }

    //Delete ticket
    [HttpDelete("{ticketId:guid}")]
    public async Task<IActionResult> DeleteTicket(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var isDeleted = await _ticketService.DeleteTicketAsync(ticketId, Guid.Parse(userId));
        if (!isDeleted)
        {
            return NotFound(new
            {
                Message = "Ticket not Found"
            });
        }

        return Ok(new
        {
            Message = "Ticket Deleted SuccessFully."
        });
    }

    //Customer Reopen Ticket
    [HttpPatch("{ticketId:guid}/reopen")]
    public async Task<IActionResult> ReopenTicket(
    Guid ticketId,
    ReopenTicketDto dto)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        var result = await _ticketService.ReopenTicketAsync(
            ticketId,
            Guid.Parse(customerId),
            dto.Reason
        );

        if (!result)
        {
            return BadRequest("Ticket cannot be reopened.");
        }

        return Ok(new { Message = "Ticket reopened successfully." });
    }

    //Close Ticket
    [HttpPatch("{ticketId:guid}/close")]
    public async Task<IActionResult> CloseTicket(
    Guid ticketId,
    CloseTicketDto dto)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        var result = await _ticketService.CloseTicketAsync(
            ticketId,
            Guid.Parse(customerId),
            dto.Feedback
        );

        if (!result)
        {
            return BadRequest("Ticket cannot be closed.");
        }

        return Ok(new { Message = "Ticket closed successfully." });
    }

    //Customer serach ticket
    [HttpGet("search")]
    public async Task<IActionResult> SearchMyTickets([FromQuery] string search)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        var tickets = await _ticketService.SearchMyTicketsAsync(
            Guid.Parse(customerId),
            search
        );

        return Ok(tickets);
    }

    //Customer Filter Ticket
    [HttpGet("my-ticket/filter")]
    public async Task<IActionResult> FilterMyTickets(
                                [FromQuery] string? status,
                                [FromQuery] string? priority
                                )
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (customerId == null)
        {
            return Unauthorized();
        }

        var ticket = _ticketService.FilterMyTicketsAsync(Guid.Parse(customerId), status, priority);

        return Ok(ticket);
    }

    //Customer Sort Ticket
    [HttpGet("my-tickets/sort")]
    public async Task<IActionResult> SortMyTickets(
    [FromQuery] string sortBy,
    [FromQuery] string sortOrder)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        var tickets = await _ticketService.SortMyTicketsAsync(
            Guid.Parse(customerId),
            sortBy,
            sortOrder
        );

        return Ok(tickets);
    }

    //Ticket Pagination
    [HttpGet("my-tickets/paginated")]
    public async Task<IActionResult> GetMyTicketsPaginated(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Invalid page or pageSize.");
        }

        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        var tickets = await _ticketService.GetMyTicketsPaginatedAsync(
            Guid.Parse(customerId),
            page,
            pageSize
        );

        return Ok(tickets);
    }

    //Customer Get Dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetCustomerDashboard()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var dashboard = await _ticketService.GetCustomerDashboardAsync(userId);

        return Ok(dashboard);
    }
}