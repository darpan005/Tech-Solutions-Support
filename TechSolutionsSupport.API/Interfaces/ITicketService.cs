using TechSolutionsSupport.API.Models;
using TechSolutionsSupport.API.DTOs;
using Microsoft.AspNetCore.Http;

namespace TechSolutionsSupport.API.Interfaces;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(CreateTicketDto dto, Guid customerId);

    Task<List<Ticket>> GetMyTicketsAsync(Guid customerId);

    Task<Ticket?> GetTicketByIdAsync(Guid ticketId, Guid customerId);

    Task<Ticket?> UpdateTicketAsync(Guid ticketId, UpdateTicketDto dto, Guid customerId);

    Task<bool> DeleteTicketAsync(Guid ticketid, Guid customerId);

    Task<bool> AssignTicketAsync(Guid ticketId, Guid agentId, Guid adminId);

    Task<PaginationResponseDto<Ticket>> GetAssignedTicketsAsync(
    Guid agentId,
    int page,
    int pageSize);

    Task<Ticket?> GetAssignedTicketByIdAsync(Guid ticketId, Guid agentId);

    Task<bool> UpdateTicketStatusAsync(Guid ticketId, Guid agentId, string status);

    Task<bool> ResolveTicketAsync(Guid ticketId, Guid agentId, string ResolutionMessage);

    Task<bool> AddInternalNoteAsync(Guid ticketId, Guid agentId, string note);

    Task<bool> SendMessageAsync(Guid ticketId, Guid senderId, string message);

    Task<List<TicketMessage>> GetTicketMessagesAsync(Guid ticketId, Guid userId);

    Task<TicketAttachment?> UploadAttachmentAsync(Guid ticketId, Guid userId, IFormFile file);

    Task<TicketAttachment?> GetAttachmentAsync(Guid attachmentId, Guid userId);

    Task<List<TicketAttachment>> GetTicketAttachmentsAsync(Guid ticketId, Guid userId);

    Task<List<TicketHistory>> GetTicketHistoryAsync(Guid ticketId, Guid userId);

    Task<PaginationResponseDto<Ticket>> GetAllTicketsAsync(
    int page,
    int pageSize);

    Task<List<AdminUserResponseDto>> GetAllCustomersAsync();

    Task<List<AdminUserResponseDto>> GetAllAgentsAsync();

    Task<PaginationResponseDto<Ticket>> GetUnassignedTicketsAsync(
    int page,
    int pageSize);

    Task<bool> UpdateUserStatusAsync(Guid userId, bool isActive);

    Task<PaginationResponseDto<Ticket>> GetFilteredTicketsAsync(
       string? search,
       string? status,
       string? priority,
       Guid? agentId,
       int page,
       int pageSize);

    Task<bool> ReopenTicketAsync(Guid ticketId, Guid customerId, string reason);

    Task<bool> CloseTicketAsync(Guid ticketId, Guid customerId, string? feedback);

    Task<List<Ticket>> SearchMyTicketsAsync(Guid customerId, string search);

    Task<List<Ticket>> FilterMyTicketsAsync(Guid customerId, string? status, string? priority);

    Task<List<Ticket>> SortMyTicketsAsync(Guid customerId, string sortBy, string sortOrder);

    Task<PaginationResponseDto<Ticket>> GetMyTicketsPaginatedAsync(Guid customerId, int page, int pageSize);

    Task<AdminDashboardDto> GetAdminDashboardDtoAsync();

    Task<AgentDashboardDto> GetAgentDashboardAsync(Guid agentId);

    Task<CustomerDashboardDto> GetCustomerDashboardAsync(Guid customerId);

    Task<List<TicketReportDto>> GetTicketStatusReportAsync();

    Task<List<TicketReportDto>> GetTicketPriorityReportAsync();

    Task<List<AgentPerformanceReportDto>> GetAgentPerformanceReportAsync();


}