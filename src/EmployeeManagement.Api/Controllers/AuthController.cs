using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IConfiguration configuration, IHostEnvironment environment, TimeProvider clock) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("dev-token")]
    public ActionResult<object> CreateDevelopmentToken([FromBody] DevelopmentTokenRequest request)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (request.Role is not ("Admin" or "Employee"))
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]> { [nameof(request.Role)] = ["Role must be Admin or Employee."] }));

        var configuredKey = configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(configuredKey) || Encoding.UTF8.GetByteCount(configuredKey) < 32)
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "JWT signing key is not configured",
                detail: "Set Jwt:SigningKey using a secret store or the Jwt__SigningKey environment variable (at least 32 bytes). Do not commit it.");

        var issuer = configuration["Jwt:Issuer"] ?? "employee-management-api";
        var audience = configuration["Jwt:Audience"] ?? "employee-management-client";
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuredKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var expiresAt = clock.GetUtcNow().AddMinutes(20);
        var token = new JwtSecurityToken(issuer, audience,
            [new Claim(ClaimTypes.Name, "week-two-demo"), new Claim(ClaimTypes.Role, request.Role)],
            expires: expiresAt.UtcDateTime, signingCredentials: credentials);
        return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), tokenType = "Bearer", expiresIn = 1200 });
    }
}

public sealed class DevelopmentTokenRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Role { get; init; } = "Employee";
}
