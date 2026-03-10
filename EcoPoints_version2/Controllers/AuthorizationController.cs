using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAuthService = EcoPoints_version2.Services.IAuthorizationService;

[Route("api/[controller]")]
[ApiController]
public class AuthorizationController : ControllerBase
{
    private readonly MyAuthService _auth;

    public AuthorizationController(MyAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("user-register")]
    public async Task<IActionResult> RegisterUser(UserRegisterDto dto)
    {
        var result = await _auth.RegisterUserAsync(dto);

        if (!result)
            return BadRequest(ApiResponseExtensions.Fail("Email already exists"));

        return Ok(ApiResponseExtensions.Success(null, "User registered"));
    }

    [HttpPost("operator-register")]
    [Authorize(Roles = "ADMIN")] // only admins can register operators
    public async Task<IActionResult> RegisterOperator(OperatorRegisterDto dto)
    {
        var result = await _auth.RegisterOperatorAsync(dto);

        if (!result)
            return BadRequest(ApiResponseExtensions.Fail("Operator already exists"));

        return Ok(ApiResponseExtensions.Success(null, "Operator registered"));
    }

    [HttpPost("user-login")]
    public async Task<IActionResult> Login(UserLoginDto dto)
    {
        var token = await _auth.LoginUserAsync(dto);

        if (token == null)
            return Unauthorized(ApiResponseExtensions.Fail("Invalid credentials"));

        return Ok(ApiResponseExtensions.Success(token, "Login successful"));
    }

    [HttpPost("operator-login")]
    public async Task<IActionResult> OperatorLogin(OperatorLoginDto dto)
    {
        var token = await _auth.LoginOperatorAsync(dto);

        if (token == null)
            return Unauthorized(ApiResponseExtensions.Fail("Invalid credentials"));

        return Ok(ApiResponseExtensions.Success(token, "Login successful"));
    }
}