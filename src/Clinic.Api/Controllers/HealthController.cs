using Microsoft.AspNetCore.Mvc; using Clinic.Infrastructure; using Microsoft.EntityFrameworkCore;
namespace Clinic.Api.Controllers; [ApiController][Route("health")][Tags("Health")]
public sealed class HealthController(ClinicDbContext db):ControllerBase{[HttpGet]public async Task<IActionResult>Get(){var ok=await db.Database.CanConnectAsync();return Ok(new{status=ok?"ok":"degraded",database=ok?"connected":"unavailable",utc=DateTime.UtcNow});}}
