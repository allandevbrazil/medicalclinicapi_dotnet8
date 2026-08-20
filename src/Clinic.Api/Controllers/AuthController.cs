using Clinic.Application; using BCrypt.Net; using Clinic.Domain; using Clinic.Infrastructure; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace Clinic.Api.Controllers;
[ApiController][Route("api/v1/auth")]
public sealed class AuthController(ClinicDbContext db,IJwtTokenService jwt):ControllerBase{
 [HttpPost("login")][ProducesResponseType(typeof(AuthResponse),200)][ProducesResponseType(401)] public async Task<IActionResult> Login(LoginRequest r){var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==r.Email&&x.IsActive);if(u is null||!BCrypt.Net.BCrypt.Verify(r.Password,u.PasswordHash))return Unauthorized(new{message="Credenciais inválidas."});return Ok(jwt.Create(u));}
 [HttpGet("me")][Microsoft.AspNetCore.Authorization.Authorize] public async Task<IActionResult> Me(){var id=Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value??User.FindFirst("sub")!.Value);return Ok(await db.Users.Where(x=>x.Id==id).Select(x=>new{x.Id,x.Name,x.Email,x.Role,x.IsActive}).SingleAsync());}
}
