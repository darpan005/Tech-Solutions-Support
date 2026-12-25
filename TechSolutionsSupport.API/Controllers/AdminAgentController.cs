using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Models;
using TechSolutionsSupport.API.Interfaces;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/admin/agents")]
[Authorize(Roles = "Admin")]
public class AdminAgentController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITicketService _ticketService;

    public AdminAgentController(UserManager<ApplicationUser> userManager,
                                ITicketService ticketService)
    {
        _userManager = userManager;
        _ticketService = ticketService;
    }

    //Create Agent
    [HttpPost]
    public async Task<IActionResult> CreateAgent(CreateAgentDto dto)
    {
        var agent = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(agent, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        await _userManager.AddToRoleAsync(agent, "Agent");

        return Ok(new
        {
            Message = "Agent is Created.",
            agentId = agent.Id
        });
    }

    //Get All Agents
    [HttpGet]
    public async Task<IActionResult> GetAllAgents()
    {
        var agents = await _ticketService.GetAllAgentsAsync();

        return Ok(agents);
    }

    // Activate / Deactivate User
    [HttpPatch("{userId:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        Guid userId,
        UpdateUserStatusDto dto)
    {
        var result = await _ticketService.UpdateUserStatusAsync(
            userId,
            dto.IsActive
        );

        if (!result)
        {
            return BadRequest("Unable to update user status.");
        }

        return Ok(new
        {
            Message = dto.IsActive
                ? "User activated successfully."
                : "User deactivated successfully."
        });
    }
}