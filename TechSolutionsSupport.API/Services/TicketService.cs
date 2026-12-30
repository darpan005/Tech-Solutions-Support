using TechSolutionsSupport.API.Interfaces;
using TechSolutionsSupport.API.Data;
using TechSolutionsSupport.API.Models;
using TechSolutionsSupport.API.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechSolutionsSupport.API.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<TicketService> _logger;

    public TicketService(AppDbContext context,
                         UserManager<ApplicationUser> userManager,
                         IWebHostEnvironment environment,
                         ILogger<TicketService> logger)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
        _logger = logger;
    }

    //reusable History Logging 
    private void AddTicketHistory(
    Guid ticketId,
    Guid userId,
    string action,
    string? oldValue = null,
    string? newValue = null)
    {
        var history = new TicketHistory
        {
            TicketId = ticketId,
            UserId = userId,
            Action = action,
            OldValue = oldValue,
            NewValue = newValue,
            CreatedAt = DateTime.UtcNow
        };

        _context.TicketHistories.Add(history);
    }

    //Create Ticketts
    public async Task<Ticket> CreateTicketAsync(CreateTicketDto dto, Guid customerId)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            CustomerId = customerId,
        };

        //Get Available agents
        var agentId = await GteAvailableAgentAsync();

        //Ticket Assign If available
        ticket.AssignedAgentId = agentId;

        _context.Tickets.Add(ticket);

        //Reacord Ticket Created
        AddTicketHistory(ticket.Id, customerId, "Ticket Created", null, "Open");

        //Record Ticket Automatically assigned
        if (agentId != null)
        {
            AddTicketHistory(ticket.Id, customerId, "Ticket Automatically Assigned", null, agentId.ToString());
        }


        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Ticket created successfully. TicketId:{TicketId}, CustomerId:{CustomerId}",
                ticket.Id, ticket.CustomerId
        );

        // Log automatic assignment
        if (agentId != null)
        {
            _logger.LogInformation(
                "Ticket automatically assigned. TicketId: {TicketId}, AgentId: {AgentId}",
                ticket.Id,
                agentId
            );
        }
        else
        {
            _logger.LogInformation(
                "Ticket created without agent assignment. No available agent found. TicketId: {TicketId}",
                ticket.Id
            );
        }

        return ticket;
    }

    //Get All ticket
    public async Task<List<Ticket>> GetMyTicketsAsync(Guid customerId)
    {
        var tickets = await _context.Tickets
            .Where(t => t.CustomerId == customerId && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tickets;
    }

    //Get ticket by Id
    public async Task<Ticket?> GetTicketByIdAsync(Guid ticketId, Guid customerId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.CustomerId == customerId && !t.IsDeleted);

        return ticket;
    }

    //Update Ticket
    public async Task<Ticket?> UpdateTicketAsync(Guid ticketId, UpdateTicketDto dto, Guid customerId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.CustomerId == customerId && !t.IsDeleted);
        if (ticket == null)
        {
            return null;
        }
        if (ticket.Status != "Open")
        {
            return null;
        }

        //Record Ticket Title changes
        if (ticket.Title != dto.Title)
        {
            AddTicketHistory(ticket.Id, customerId, "Title Changed", ticket.Title, dto.Title);
        }

        //Record Decription
        if (ticket.Description != dto.Description)
        {
            AddTicketHistory(ticket.Id, customerId, "Description Changed", ticket.Description, dto.Description);
        }

        //Record Priority Changed
        if (ticket.Priority != dto.Priority)
        {
            AddTicketHistory(ticket.Id, customerId, "Priority Changed", ticket.Priority, dto.Priority);
        }

        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.Priority = dto.Priority;

        await _context.SaveChangesAsync();

        return ticket;
    }


    //Delete Id
    public async Task<bool> DeleteTicketAsync(Guid ticketId, Guid customerId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.CustomerId == customerId);
        if (ticket == null)
        {
            return false;
        }
        if (ticket.Status != "Open")
        {
            return false;
        }

        AddTicketHistory(ticket.Id, customerId, "Ticket Deleted", "Open", "Deleted");

        ticket.IsDeleted = true;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;

    }


    //Admin Assign Ticket to Agent
    public async Task<bool> AssignTicketAsync(Guid ticketId, Guid agentId, Guid adminId)
    {
        // Find Ticket
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Ticket assignment failed. Ticket not found. TicketId: {TicketId}",
                ticketId
            );

            return false;
        }

        // Find Agent
        var agent = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == agentId);

        if (agent == null || !agent.IsActive)
        {
            _logger.LogWarning(
                "Ticket assignment failed. Agent not found or inactive. AgentId: {AgentId}",
                agentId
            );

            return false;
        }

        // Check Role
        var isAgent = await _userManager.IsInRoleAsync(agent, "Agent");

        if (!isAgent)
        {
            _logger.LogWarning(
                "Ticket assignment failed. User is not an Agent. AgentId: {AgentId}",
                agentId
            );

            return false;
        }

        var oldAgentId = ticket.AssignedAgentId?.ToString();

        ticket.AssignedAgentId = agentId;
        ticket.UpdatedAt = DateTime.UtcNow;

        var action = oldAgentId == null
            ? "Ticket Assigned"
            : "Ticket Reassigned";

        AddTicketHistory(ticket.Id, adminId, action, oldAgentId, agentId.ToString());

        await _context.SaveChangesAsync();

        // Successful assignment log
        _logger.LogInformation(
            "Ticket assigned successfully. TicketId: {TicketId}, AgentId: {AgentId}, AdminId: {AdminId}",
            ticketId,
            agentId,
            adminId
        );

        return true;
    }


    //Agent Get Assigned Tickets
    public async Task<PaginationResponseDto<Ticket>> GetAssignedTicketsAsync(
    Guid agentId,
    int page,
    int pageSize)
    {
        // Pagination validation
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => t.AssignedAgentId == agentId && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        var totalRecords = await query.CountAsync();

        var tickets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginationResponseDto<Ticket>
        {
            Data = tickets,
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize)
        };
    }

    //Agent Get Ticket By Id
    public async Task<Ticket?> GetAssignedTicketByIdAsync(
    Guid ticketId,
    Guid agentId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t =>
                t.Id == ticketId &&
                t.AssignedAgentId == agentId &&
                !t.IsDeleted
            );

        return ticket;
    }


    //Agent Update Ticket Status
    public async Task<bool> UpdateTicketStatusAsync(Guid ticketId, Guid agentId, string status)
    {
        var allowedStatus = new[]
        {
        "Open",
        "In Progress",
        "Waiting For Customer",
        "Resolved",
        "Closed"
    };

        if (!allowedStatus.Contains(status))
        {
            _logger.LogWarning(
                "Status update failed. Invalid status: {Status}",
                status
            );

            return false;
        }

        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.AssignedAgentId == agentId && !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Status update failed. Ticket not found or not assigned to agent. TicketId: {TicketId}, AgentId: {AgentId}",
                ticketId,
                agentId
            );

            return false;
        }

        if (ticket.Status == "Closed")
        {
            _logger.LogWarning(
                "Status update failed. Ticket is already closed. TicketId: {TicketId}",
                ticketId
            );

            return false;
        }

        var oldStatus = ticket.Status;

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(ticket.Id, agentId, "Status Changed", oldStatus, status);

        if (status == "Resolved")
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }
        else
        {
            ticket.ResolvedAt = null;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Ticket status updated successfully. TicketId: {TicketId}, OldStatus: {OldStatus}, NewStatus: {NewStatus}, AgentId: {AgentId}",
            ticketId,
            oldStatus,
            status,
            agentId
        );

        return true;
    }

    //Agent Show How Ticket Resolved
    public async Task<bool> ResolveTicketAsync(Guid ticketId, Guid agentId, string resolutionMessage)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.AssignedAgentId == agentId && !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Ticket resolution failed. Ticket not found or not assigned to agent. TicketId: {TicketId}, AgentId: {AgentId}",
                ticketId,
                agentId
            );

            return false;
        }

        if (ticket.Status == "Closed" || ticket.Status == "Resolved")
        {
            _logger.LogWarning(
                "Ticket resolution failed. Ticket is already {Status}. TicketId: {TicketId}",
                ticket.Status,
                ticketId
            );

            return false;
        }

        var oldStatus = ticket.Status;

        ticket.ResolutionMessage = resolutionMessage;
        ticket.Status = "Resolved";

        ticket.ResolvedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(ticket.Id, agentId, "Ticket Resolved", oldStatus, "Resolved");

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Ticket resolved successfully. TicketId: {TicketId}, AgentId: {AgentId}",
            ticketId,
            agentId
        );

        return true;
    }

    //Agent Take Notes from Tickets
    public async Task<bool> AddInternalNoteAsync(Guid ticketId, Guid agentId, string note)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.AssignedAgentId == agentId && !t.IsDeleted);
        if (ticket == null)
        {
            return false;
        }

        var ticketNote = new TicketNote
        {
            TicketId = ticketId,
            AgentId = agentId,
            Note = note,
            CreatedAt = DateTime.UtcNow
        };

        _context.TicketNotes.Add(ticketNote);
        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(ticket.Id, agentId, "Internal Note Added", null, "Internal Note");

        await _context.SaveChangesAsync();

        return true;
    }

    //Customer Send Message
    public async Task<bool> SendMessageAsync(Guid ticketId, Guid senderId, string message)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Message sending failed. Ticket not found. TicketId: {TicketId}",
                ticketId
            );

            return false;
        }

        var sender = await _userManager.FindByIdAsync(senderId.ToString());

        if (sender == null || !sender.IsActive)
        {
            _logger.LogWarning(
                "Message sending failed. Sender not found or inactive. SenderId: {SenderId}",
                senderId
            );

            return false;
        }

        bool isCustomer = ticket.CustomerId == senderId &&
                          await _userManager.IsInRoleAsync(sender, "Customer");

        bool isAssignedAgent = ticket.AssignedAgentId == senderId &&
                               await _userManager.IsInRoleAsync(sender, "Agent");

        if (!isCustomer && !isAssignedAgent)
        {
            _logger.LogWarning(
                "Message sending failed. User is not authorized for this ticket. TicketId: {TicketId}, SenderId: {SenderId}",
                ticketId,
                senderId
            );

            return false;
        }

        if (ticket.Status == "Closed")
        {
            _logger.LogWarning(
                "Message sending failed. Ticket is closed. TicketId: {TicketId}",
                ticketId
            );

            return false;
        }

        var ticketMessage = new TicketMessage
        {
            TicketId = ticketId,
            SenderId = senderId,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };

        _context.TicketMessages.Add(ticketMessage);

        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(ticket.Id, senderId, "Message Sent", null, "Ticket Message");

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Message sent successfully. TicketId: {TicketId}, SenderId: {SenderId}",
            ticketId,
            senderId
        );

        return true;
    }

    // Customer-Agent Get Ticket Message
    public async Task<List<TicketMessage>> GetTicketMessagesAsync(
    Guid ticketId,
    Guid userId)
    {
        // 1. Find ticket
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && !t.IsDeleted);

        if (ticket == null)
        {
            return new List<TicketMessage>();
        }

        // 2. Find user
        var user = await _userManager.FindByIdAsync(
            userId.ToString()
        );

        if (user == null || !user.IsActive)
        {
            return new List<TicketMessage>();
        }

        // 3. Check permissions
        bool isCustomer = ticket.CustomerId == userId &&
            await _userManager.IsInRoleAsync(user, "Customer");

        bool isAssignedAgent = ticket.AssignedAgentId == userId &&
            await _userManager.IsInRoleAsync(user, "Agent");

        if (!isCustomer && !isAssignedAgent)
        {
            return new List<TicketMessage>();
        }

        // 4. Get messages
        var messages = await _context.TicketMessages
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        return messages;
    }


    //Upload attachmetns
    public async Task<TicketAttachment?> UploadAttachmentAsync(Guid ticketId, Guid userId, IFormFile file)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && !t.IsDeleted);

        if (ticket == null || ticket.Status == "Closed")
        {
            _logger.LogWarning(
                "Attachment upload failed. Ticket not found or closed. TicketId: {TicketId}",
                ticketId
            );

            return null;
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null || !user.IsActive)
        {
            _logger.LogWarning(
                "Attachment upload failed. User not found or inactive. UserId: {UserId}",
                userId
            );

            return null;
        }

        // Check ticket owner and agent
        bool isCustomer = ticket.CustomerId == userId &&
                          await _userManager.IsInRoleAsync(user, "Customer");

        bool isAssignedAgent = ticket.AssignedAgentId == userId &&
                               await _userManager.IsInRoleAsync(user, "Agent");

        if (!isCustomer && !isAssignedAgent)
        {
            _logger.LogWarning(
                "Attachment upload failed. Unauthorized user. TicketId: {TicketId}, UserId: {UserId}",
                ticketId,
                userId
            );

            return null;
        }

        // Validate file
        if (file == null || file.Length == 0)
        {
            _logger.LogWarning(
                "Attachment upload failed. File is empty. TicketId: {TicketId}, UserId: {UserId}",
                ticketId,
                userId
            );

            return null;
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            _logger.LogWarning(
                "Attachment upload failed. File exceeds 5 MB. TicketId: {TicketId}, FileSize: {FileSize}",
                ticketId,
                file.Length
            );

            return null;
        }

        var allowedExtextions = new[]
        {
        ".jpg",
        ".jpeg",
        ".pdf",
        ".png",
        ".txt"
    };

        var extention = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtextions.Contains(extention))
        {
            _logger.LogWarning(
                "Attachment upload failed. Invalid file extension: {Extension}, TicketId: {TicketId}",
                extention,
                ticketId
            );

            return null;
        }

        // Create unique name
        var uniqueFileName = $"{Guid.NewGuid()}{extention}";

        // Create folder path
        var folderPath = Path.Combine(
            _environment.ContentRootPath, "Attachments"
        );

        Directory.CreateDirectory(folderPath);

        var filePath = Path.Combine(folderPath, uniqueFileName);

        // Save actual file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Save file info in DB
        var attachment = new TicketAttachment
        {
            TicketId = ticketId,
            UploadedById = userId,
            FileName = Path.GetFileName(file.FileName),
            FilePath = filePath,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        _context.TicketAttachments.Add(attachment);

        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(
            ticket.Id,
            userId,
            "Attachment Uploaded",
            null,
            Path.GetFileName(file.FileName)
        );

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Attachment uploaded successfully. TicketId: {TicketId}, UserId: {UserId}, FileSize: {FileSize}",
            ticketId,
            userId,
            file.Length
        );

        return attachment;
    }


    //Download Ticket
    public async Task<TicketAttachment?> GetAttachmentAsync(Guid attachmentId, Guid userId)
    {
        var attachment = await _context.TicketAttachments
            .FirstOrDefaultAsync(a => a.Id == attachmentId);
        if (attachment == null)
        {
            return null;
        }

        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == attachment.TicketId && !t.IsDeleted);
        if (ticket == null)
        {
            return null;
        }

        //Find Login user
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || !user.IsActive)
        {
            return null;
        }

        //Check  Permission
        bool isCustomer = ticket.CustomerId == userId && await _userManager.IsInRoleAsync(user, "Customer");
        bool isAssignedAgent = ticket.AssignedAgentId == userId && await _userManager.IsInRoleAsync(user, "Agent");

        if (!isCustomer && !isAssignedAgent)
        {
            return null;
        }

        return attachment;
    }

    //Get Ticket attachment details
    public async Task<List<TicketAttachment>> GetTicketAttachmentsAsync(
    Guid ticketId,
    Guid userId)
    {
        // 1. Find ticket
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && !t.IsDeleted);

        if (ticket == null)
            return new List<TicketAttachment>();

        // 2. Find logged-in user
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null || !user.IsActive)
            return new List<TicketAttachment>();

        // 3. Check permissions
        bool isCustomer = ticket.CustomerId == userId &&
            await _userManager.IsInRoleAsync(user, "Customer");

        bool isAssignedAgent = ticket.AssignedAgentId == userId &&
            await _userManager.IsInRoleAsync(user, "Agent");

        if (!isCustomer && !isAssignedAgent)
            return new List<TicketAttachment>();

        // 4. Get ticket attachments
        var attachments = await _context.TicketAttachments
            .Where(a => a.TicketId == ticketId)
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync();

        return attachments;
    }


    //Get Ticket History
    public async Task<List<TicketHistory>> GetTicketHistoryAsync(Guid ticketId, Guid userId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
        {
            return new List<TicketHistory>();
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null || !user.IsActive)
        {
            return new List<TicketHistory>();
        }

        bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        bool isCustomer = !ticket.IsDeleted &&
            ticket.CustomerId == userId &&
            await _userManager.IsInRoleAsync(user, "Customer");

        bool isAssignedAgent = !ticket.IsDeleted &&
            ticket.AssignedAgentId == userId &&
            await _userManager.IsInRoleAsync(user, "Agent");

        if (!isAdmin && !isCustomer && !isAssignedAgent)
        {
            return new List<TicketHistory>();
        }

        var history = await _context.TicketHistories
            .Where(h => h.TicketId == ticketId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();

        return history;
    }


    //Admin get all Tickets
    public async Task<PaginationResponseDto<Ticket>> GetAllTicketsAsync(
        int page,
        int pageSize)
    {
        // Validation
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        var totalRecords = await query.CountAsync();

        var tickets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginationResponseDto<Ticket>
        {
            Data = tickets,
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
        };
    }

    //Admin Get All Customer
    public async Task<List<AdminUserResponseDto>> GetAllCustomersAsync()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");

        var response = customers.Select(user => new AdminUserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        }).ToList();

        return response;
    }

    //Admin get All Agents
    public async Task<List<AdminUserResponseDto>> GetAllAgentsAsync()
    {
        var agents = await _userManager.GetUsersInRoleAsync("Agent");

        var response = agents.Select(user => new AdminUserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        }).ToList();

        return response;
    }

    //Agent view UnAssigned Tickets
    public async Task<PaginationResponseDto<Ticket>> GetUnassignedTicketsAsync(
    int page,
    int pageSize)
    {
        // Pagination validation
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => t.AssignedAgentId == null && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        var totalRecords = await query.CountAsync();

        var tickets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginationResponseDto<Ticket>
        {
            Data = tickets,
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize)
        };
    }

    // Admin Updater User Status
    public async Task<bool> UpdateUserStatusAsync(Guid userId, bool isActive)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            _logger.LogWarning(
                "User status update failed. User not found. UserId: {UserId}",
                userId
            );

            return false;
        }

        var roles = await _userManager.GetRolesAsync(user);

        if (!roles.Contains("Customer") && !roles.Contains("Agent"))
        {
            _logger.LogWarning(
                "User status update failed. User is not a Customer or Agent. UserId: {UserId}",
                userId
            );

            return false;
        }

        var oldStatus = user.IsActive;

        user.IsActive = isActive;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "User status update failed. Identity errors: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description))
            );

            return false;
        }

        _logger.LogInformation(
            "User status updated successfully. UserId: {UserId}, OldStatus: {OldStatus}, NewStatus: {NewStatus}",
            userId,
            oldStatus,
            isActive
        );

        return true;
    }


    private async Task<Guid?> GteAvailableAgentAsync()
    {
        var agents = await _userManager.GetUsersInRoleAsync("Agent");

        var activeAgents = agents
                .Where(a => a.IsActive)
                .ToList();
        if (!activeAgents.Any())
        {
            return null;
        }

        var agentWorkloads = await _context.Tickets
            .Where(t => !t.IsDeleted && t.AssignedAgentId != null)
            .GroupBy(t => t.AssignedAgentId)
            .Select(g => new
            {
                AgentId = g.Key,
                TicketCount = g.Count()
            })
            .ToListAsync();

        var SelectedAgent = activeAgents
                .Select(agent => new
                {
                    AgentId = agent.Id,
                    TicketCount = agentWorkloads
                        .FirstOrDefault(w => w.AgentId == agent.Id)?.TicketCount ?? 0
                })
                .OrderBy(a => a.TicketCount)
                .First();

        return SelectedAgent.AgentId;
    }

    //Admin FIlter Tickets
    public async Task<PaginationResponseDto<Ticket>> GetFilteredTicketsAsync(
    string? search,
    string? status,
    string? priority,
    Guid? agentId,
    int page,
    int pageSize)
    {
        // Pagination validation
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => !t.IsDeleted);

        // Search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                EF.Functions.ILike(t.Title, $"%{search}%"));
        }

        // Status filter
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        // Priority filter
        if (!string.IsNullOrWhiteSpace(priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        // Agent filter
        if (agentId.HasValue)
        {
            query = query.Where(t => t.AssignedAgentId == agentId.Value);
        }

        // Sorting
        query = query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        // Total records after applying filters
        var totalRecords = await query.CountAsync();

        // Pagination
        var tickets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginationResponseDto<Ticket>
        {
            Data = tickets,
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize)
        };
    }

    //Reopen Ticket
    public async Task<bool> ReopenTicketAsync(Guid ticketId, Guid customerId, string reason)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t =>
                t.Id == ticketId &&
                t.CustomerId == customerId &&
                !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Ticket reopening failed. Ticket not found or does not belong to customer. TicketId: {TicketId}, CustomerId: {CustomerId}",
                ticketId,
                customerId
            );

            return false;
        }

        // Only resolved tickets can be reopened
        if (ticket.Status != "Resolved")
        {
            _logger.LogWarning(
                "Ticket reopening failed. Ticket is not resolved. TicketId: {TicketId}, CurrentStatus: {Status}",
                ticketId,
                ticket.Status
            );

            return false;
        }

        var oldStatus = ticket.Status;

        ticket.Status = "Open";
        ticket.ResolvedAt = null;
        ticket.UpdatedAt = DateTime.UtcNow;

        // Record status change
        AddTicketHistory(
            ticket.Id,
            customerId,
            "Ticket Reopened",
            oldStatus,
            "Open"
        );

        // Record customer's reason
        AddTicketHistory(
            ticket.Id,
            customerId,
            "Reopen Reason",
            null,
            reason
        );

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Ticket reopened successfully. TicketId: {TicketId}, CustomerId: {CustomerId}",
            ticketId,
            customerId
        );

        return true;
    }


    //Ticket Close
    public async Task<bool> CloseTicketAsync(
    Guid ticketId,
    Guid customerId,
    string? feedback)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t =>
                t.Id == ticketId &&
                t.CustomerId == customerId &&
                !t.IsDeleted);

        if (ticket == null)
        {
            _logger.LogWarning(
                "Ticket closing failed. Ticket not found or does not belong to customer. TicketId: {TicketId}, CustomerId: {CustomerId}",
                ticketId,
                customerId
            );

            return false;
        }

        // Only resolved tickets can be closed
        if (ticket.Status != "Resolved")
        {
            _logger.LogWarning(
                "Ticket closing failed. Ticket is not resolved. TicketId: {TicketId}, CurrentStatus: {Status}",
                ticketId,
                ticket.Status
            );

            return false;
        }

        var oldStatus = ticket.Status;

        ticket.Status = "Closed";
        ticket.UpdatedAt = DateTime.UtcNow;

        AddTicketHistory(
            ticket.Id,
            customerId,
            "Ticket Closed",
            oldStatus,
            "Closed"
        );

        // Save feedback only when provided
        if (!string.IsNullOrWhiteSpace(feedback))
        {
            AddTicketHistory(
                ticket.Id,
                customerId,
                "Customer Feedback",
                null,
                feedback
            );
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Ticket closed successfully. TicketId: {TicketId}, CustomerId: {CustomerId}",
            ticketId,
            customerId
        );

        return true;
    }



    //Customer search ticket by title
    public async Task<List<Ticket>> SearchMyTicketsAsync(
    Guid customerId,
    string search)
    {
        var tickets = await _context.Tickets
            .Where(t =>
                t.CustomerId == customerId &&
                !t.IsDeleted &&
                EF.Functions.ILike(t.Title, $"%{search}%"))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tickets;
    }

    //Filter Tickets
    public async Task<List<Ticket>> FilterMyTicketsAsync(Guid customerId, string? status, string? priority)
    {
        var query = _context.Tickets
            .Where(t => t.CustomerId == customerId && !t.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    //Customer Sort Tickets
    public async Task<List<Ticket>> SortMyTicketsAsync(Guid customerId, string sortBy, string sortOrder)
    {
        var query = _context.Tickets
            .Where(t => t.CustomerId == customerId && !t.IsDeleted);

        if (sortBy.Equals("Date", StringComparison.OrdinalIgnoreCase))
        {
            query = sortOrder.Equals("Ascending", StringComparison.OrdinalIgnoreCase)
                    ? query.OrderBy(t => t.CreatedAt)
                    : query.OrderByDescending(t => t.CreatedAt);
        }
        else if (sortBy.Equals("Priority", StringComparison.OrdinalIgnoreCase))
        {
            query = sortOrder.Equals("Ascending", StringComparison.OrdinalIgnoreCase)
                    ? query.OrderBy(t =>
                        t.Priority == "Low" ? 1 :
                        t.Priority == "Medium" ? 2 :
                        t.Priority == "High" ? 3 :
                        t.Priority == "Critical" ? 4 : 5
                        ) :
                    query.OrderByDescending(t =>
                        t.Priority == "Low" ? 1 :
                        t.Priority == "Medium" ? 2 :
                        t.Priority == "High" ? 3 :
                        t.Priority == "Critical" ? 4 : 5
                        );
        }

        return await query.ToListAsync();
    }

    //Pagincation Ticket
    public async Task<PaginationResponseDto<Ticket>> GetMyTicketsPaginatedAsync(
        Guid customerId,
        int page,
        int pageSize)
    {
        //Validate Pagination value
        if (page < 1)
        {
            page = 1;
        }
        if (pageSize < 1)
        {
            pageSize = 1;
        }
        if (pageSize > 100)
        {
            pageSize = 100;
        }

        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => t.CustomerId == customerId && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        var totalRecords = await query.CountAsync();

        var tickets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var response = new PaginationResponseDto<Ticket>
        {
            Data = tickets,
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
        };

        return response;

    }

    //Get Admin DashBoard 
    public async Task<AdminDashboardDto> GetAdminDashboardDtoAsync()
    {
        //Get all Tickets
        var tickets = _context.Tickets
        .Where(t => !t.IsDeleted);

        // Get all Customers & Agents
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        var agents = await _userManager.GetUsersInRoleAsync("Agent");

        //Calculate Dashboard Statistic
        var dashboard = new AdminDashboardDto
        {
            TotalTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(t => t.Status == "Open"),

            InProgressTickets = await tickets.CountAsync(t => t.Status == "In Progress"),

            WaitingForCustomerTickets = await tickets.CountAsync(t => t.Status == "Waiting For Customer"),

            ResolvedTickets = await tickets.CountAsync(t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(t => t.Status == "Closed"),

            UnassignedTickets = await tickets.CountAsync(t => t.AssignedAgentId == null),

            TotalCustomers = customers.Count(),

            TotalAgents = agents.Count(),

        };

        return dashboard;
    }

    //Get Agent Dashboard
    public async Task<AgentDashboardDto> GetAgentDashboardAsync(Guid agentId)
    {
        // Get tickets assigned to this agent
        var tickets = _context.Tickets
            .Where(t => t.AssignedAgentId == agentId && !t.IsDeleted);

        // Calculate dashboard statistics
        var dashboard = new AgentDashboardDto
        {
            TotalAssignedTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(t => t.Status == "Open"),

            InProgressTickets = await tickets.CountAsync(t => t.Status == "In Progress"),

            WaitingForCustomerTickets = await tickets.CountAsync(t => t.Status == "Waiting For Customer"),

            ResolvedTickets = await tickets.CountAsync(t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(t => t.Status == "Closed")
        };

        return dashboard;
    }

    //Customer Get DashBoard
    public async Task<CustomerDashboardDto> GetCustomerDashboardAsync(Guid customerId)
    {
        // Get tickets created by this customer
        var tickets = _context.Tickets
            .Where(t => t.CustomerId == customerId && !t.IsDeleted);

        // Calculate dashboard statistics
        var dashboard = new CustomerDashboardDto
        {
            TotalTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(t => t.Status == "Open"),

            InProgressTickets = await tickets.CountAsync(t => t.Status == "In Progress"),

            WaitingForCustomerTickets = await tickets.CountAsync(t => t.Status == "Waiting For Customer"),

            ResolvedTickets = await tickets.CountAsync(t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(t => t.Status == "Closed")
        };

        return dashboard;
    }

    //Ticket Report using Status
    public async Task<List<TicketReportDto>> GetTicketStatusReportAsync()
    {
        var report = await _context.Tickets
            .Where(t => !t.IsDeleted)
            .GroupBy(t => t.Status)
            .Select(g => new TicketReportDto
            {
                Name = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return report;
    }

    //Ticket Report using Priority
    public async Task<List<TicketReportDto>> GetTicketPriorityReportAsync()
    {
        var report = await _context.Tickets
            .Where(t => !t.IsDeleted)
            .GroupBy(t => t.Priority)
            .Select(g => new TicketReportDto
            {
                Name = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return report;
    }

    //Admin get Agents Performance
    public async Task<List<AgentPerformanceReportDto>> GetAgentPerformanceReportAsync()
    {
        // Get all agents
        var agents = await _userManager.GetUsersInRoleAsync("Agent");

        var report = new List<AgentPerformanceReportDto>();

        foreach (var agent in agents)
        {
            // Get tickets assigned to this agent
            var tickets = _context.Tickets
                .Where(t => t.AssignedAgentId == agent.Id && !t.IsDeleted);

            // Calculate agent performance
            var agentReport = new AgentPerformanceReportDto
            {
                AgentId = agent.Id,
                AgentName = agent.FullName,

                TotalAssignedTickets = await tickets.CountAsync(),

                OpenTickets = await tickets.CountAsync(t => t.Status == "Open"),

                InProgressTickets = await tickets.CountAsync(t => t.Status == "In Progress"),

                ResolvedTickets = await tickets.CountAsync(t => t.Status == "Resolved"),

                ClosedTickets = await tickets.CountAsync(t => t.Status == "Closed")
            };

            report.Add(agentReport);
        }

        return report;
    }

}