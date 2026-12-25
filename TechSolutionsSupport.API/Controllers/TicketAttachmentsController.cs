using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/attachments")]
[Authorize]
public class TicketAttachmentsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketAttachmentsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    //Upload Attachment
    [HttpPost]
    public async Task<IActionResult> UploadAttachment(Guid ticketId, [FromForm] UploadAttachmentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var attachment = await _ticketService.UploadAttachmentAsync(ticketId, Guid.Parse(userId), dto.File);
        if (attachment == null)
        {
            return BadRequest("Failed to Upload File");
        }

        return Ok(attachment);
    }


    //Download tikcet
    [HttpGet("/api/attachments/{attachmentId:guid}/download")]
    public async Task<IActionResult> DownloadAttachment(Guid attachmentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var attachment = await _ticketService.GetAttachmentAsync(attachmentId, Guid.Parse(userId));
        if (attachment == null)
        {
            return NotFound("Attachment is Not Found");
        }
        if (!System.IO.File.Exists(attachment.FilePath))
        {
            return NotFound("Physical file is not found");
        }

        return PhysicalFile(
            attachment.FilePath,
            attachment.ContentType,
            attachment.FileName
        );
    }

    //Get Ticket Attachment Details
    [HttpGet]
    public async Task<IActionResult> GetTicketAttachments(Guid ticketId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var attachments = await _ticketService.GetTicketAttachmentsAsync(
            ticketId,
            Guid.Parse(userId)
        );

        var response = attachments.Select(a => new AttachmentResponseDto
        {
            Id = a.Id,
            FileName = a.FileName,
            ContentType = a.ContentType,
            FileSize = a.FileSize,
            UploadedAt = a.UploadedAt
        }).ToList();

        return Ok(response);
    }
}