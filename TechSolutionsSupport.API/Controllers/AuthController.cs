using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechSolutionsSupport.API.DTOs;
using TechSolutionsSupport.API.Models;
using TechSolutionsSupport.API.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace TechSolutionsSupport.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly JwtService _jwtService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        JwtService jwtService
    )
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
    }

    //Register Endpoint
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return BadRequest("User Already Exist");
        }

        //Create Customer's Role
        if (!await _roleManager.RoleExistsAsync("Customer"))
        {
            await _roleManager.CreateAsync(
                new IdentityRole<Guid>("Customer")
            );
        }

        //Creating new User
        var user = new ApplicationUser
        {
            FullName = dto.FullName,
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(
            user, dto.Password
        );

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(
                             user, "Customer"
                            );

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return BadRequest(roleResult.Errors);
        }

        return Ok(new
        {
            Message = "Registration Successfull.",
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = "Customer"
        });
    }

    //Login Endpoint
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        //Find user by Email
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Unauthorized("Invalid Email or Password");
        }

        //Check Password
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid)
        {
            return Unauthorized("Invalid Email or Password");
        }

        //User active or not
        if (!user.IsActive)
        {
            return Unauthorized("Your account is not active.");
        }

        //get user roles
        var roles = await _userManager.GetRolesAsync(user);

        //Generate JWT Token
        var token = _jwtService.GenerateToken(user, roles);

        return Ok(new
        {
            Message = "Login Successfull.",
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Roles = roles
        });
    }


    //Profile Endpoint
    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
    {
        return Ok(new
        {
            Message = "You are Authenticated.",
            UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            Name = User.Identity?.Name,
            Email = User.FindFirst(ClaimTypes.Email)?.Value
        });
    }


    //Only Admin Endpoint
    [HttpGet("admin-test")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminTest()
    {
        return Ok("Welcome Admin!");
    }
}