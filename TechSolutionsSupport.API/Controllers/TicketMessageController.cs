using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/messages")]
[Authorize]
public class TicketMessageController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketMessageController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }


    //Send Message
    [HttpPost]
    public async Task<IActionResult> SendMessage(Guid ticketId, SendMessageDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!Guid.TryParse(userId,out var senderId))
        {
            return Unauthorized();
        }

        var isSend = await _ticketService.SendMessageAsync(ticketId,senderId, dto.Message);
        if (!isSend)
        {
            return BadRequest(new
            {
                message = "Unable to send message, check ticket access of status."
            });
        }

        return Ok(new
        {
            message = "message send successfully."
        });
    }


    //Get ticket Conversations
    [HttpGet]
    public async Task<IActionResult> GetMessages(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!Guid.TryParse(userId, out var currentUserId))
        {
            return Unauthorized();
        }

        var messages = await _ticketService.GetTicketMessagesAsync(ticketId,currentUserId);
        

        return Ok(messages);
    }
    
}
