using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;

    public AuthController(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto login)
    {
        if (login.Username != "admin" || login.Password != "admin123")
        {
            return Unauthorized(new
            {
                Message = "Invalid username or password."
            });
        }

        var token = _jwtService.GenerateToken(login.Username);

        return Ok(new
        {
            Token = token
        });
    }
}
