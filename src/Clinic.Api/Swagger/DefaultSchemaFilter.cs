using Microsoft.OpenApi.Any; using Microsoft.OpenApi.Models; using Swashbuckle.AspNetCore.SwaggerGen;
namespace Clinic.Api.Swagger;
public sealed class DefaultSchemaFilter : ISchemaFilter
{
 public void Apply(OpenApiSchema schema, SchemaFilterContext context)
 {
  if (context.Type == typeof(Clinic.Domain.LoginRequest)) { schema.Example = new OpenApiObject { ["email"] = new OpenApiString("admin@clinic.local"), ["password"] = new OpenApiString("Admin@123") }; }
  if (context.Type == typeof(Clinic.Domain.CreateDoctorRequest)) { schema.Example = new OpenApiObject { ["name"] = new OpenApiString("Dr. Carlos Mock"), ["email"] = new OpenApiString("carlos.mock@clinic.local"), ["password"] = new OpenApiString("Doctor@123"), ["crm"] = new OpenApiString("CRM-SP-999999"), ["specialty"] = new OpenApiString("Cardiologia"), ["phone"] = new OpenApiString("5511999990010") }; }
  if (context.Type == typeof(Clinic.Domain.CreatePatientRequest)) { schema.Example = new OpenApiObject { ["name"] = new OpenApiString("Maria Mock"), ["email"] = new OpenApiString("maria.mock@clinic.local"), ["password"] = new OpenApiString("Patient@123"), ["birthDate"] = new OpenApiString("1992-08-10"), ["phone"] = new OpenApiString("5511999990011"), ["document"] = new OpenApiString("98765432100") }; }
  if (context.Type == typeof(Clinic.Domain.CreateAppointmentRequest)) { schema.Description = "Use IDs retornados por GET /api/v1/doctors e GET /api/v1/patients. Exemplo usa placeholders válidos como UUID."; schema.Example = new OpenApiObject { ["doctorId"] = new OpenApiString("00000000-0000-0000-0000-000000000001"), ["patientId"] = new OpenApiString("00000000-0000-0000-0000-000000000002"), ["startsAtUtc"] = new OpenApiString("2030-01-15T14:00:00Z"), ["endsAtUtc"] = new OpenApiString("2030-01-15T14:30:00Z"), ["notes"] = new OpenApiString("Consulta de demonstração") }; }
  if (context.Type == typeof(Clinic.Domain.UpdateAppointmentStatusRequest)) { schema.Example = new OpenApiObject { ["status"] = new OpenApiString("Confirmed"), ["notes"] = new OpenApiString("Confirmada pelo paciente") }; }
  if (context.Type == typeof(Clinic.Domain.ConfirmRequest)) { schema.Example = new OpenApiObject { ["status"] = new OpenApiString("Confirmed") }; }
 }
}
