using Clinic.Application; using Clinic.Domain; using Microsoft.Extensions.Configuration; using Microsoft.Extensions.Logging; using Microsoft.IdentityModel.Tokens; using System.IdentityModel.Tokens.Jwt; using System.Security.Claims; using System.Text;
namespace Clinic.Infrastructure;
public sealed class JwtTokenService(IConfiguration cfg):IJwtTokenService{
 public AuthResponse Create(User user){var exp=DateTime.UtcNow.AddHours(8);var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),new Claim(ClaimTypes.Name,user.Name),new Claim(ClaimTypes.Email,user.Email),new Claim(ClaimTypes.Role,user.Role.ToString())};var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));var token=new JwtSecurityToken(cfg["Jwt:Issuer"],cfg["Jwt:Audience"],claims,expires:exp,signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));return new(new JwtSecurityTokenHandler().WriteToken(token),exp,user.Role.ToString(),user.Id.ToString(),user.Name);}
}
public sealed class MockWhatsAppService(ILogger<MockWhatsAppService> log):IWhatsAppService{
 public Task SendAppointmentConfirmationAsync(Appointment a,CancellationToken ct){log.LogInformation("MOCK WhatsApp -> patient={PatientId}, appointment={AppointmentId}, starts={StartsAt}",a.PatientId,a.Id,a.StartsAtUtc);return Task.CompletedTask;}
}
