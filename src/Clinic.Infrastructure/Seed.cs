using Clinic.Domain; using Microsoft.EntityFrameworkCore; using BCrypt.Net;
namespace Clinic.Infrastructure;
public static class SeedData{
 public static async Task InitializeAsync(ClinicDbContext db){await db.Database.EnsureCreatedAsync();if(await db.Users.AnyAsync())return;
  var admin=new User{Name="Administrador",Email="admin@clinic.local",PasswordHash=BCrypt.Net.BCrypt.HashPassword("Admin@123"),Role=UserRole.Admin};
  var recep=new User{Name="Recepção",Email="recepcao@clinic.local",PasswordHash=BCrypt.Net.BCrypt.HashPassword("Recepcao@123"),Role=UserRole.Receptionist};
  var du=new User{Name="Dra. Ana Silva",Email="ana.silva@clinic.local",PasswordHash=BCrypt.Net.BCrypt.HashPassword("Doctor@123"),Role=UserRole.Doctor};
  var pu=new User{Name="João Paciente",Email="joao.paciente@clinic.local",PasswordHash=BCrypt.Net.BCrypt.HashPassword("Patient@123"),Role=UserRole.Patient};
  db.Users.AddRange(admin,recep,du,pu); await db.SaveChangesAsync();
  var doctor=new Doctor{UserId=du.Id,Crm="CRM-SP-123456",Specialty="Clínica Médica",Phone="5511999990001"};
  var patient=new Patient{UserId=pu.Id,BirthDate=new DateOnly(1990,5,20),Phone="5511999990002",Document="12345678900"}; db.Doctors.Add(doctor);db.Patients.Add(patient);await db.SaveChangesAsync();
  var baseDay=DateTime.UtcNow.Date.AddDays(1).AddHours(14); for(int i=0;i<5;i++){var a=new Appointment{DoctorId=doctor.Id,PatientId=patient.Id,StartsAtUtc=baseDay.AddDays(i),EndsAtUtc=baseDay.AddDays(i).AddMinutes(30),Notes="Consulta de retorno",Status=AppointmentStatus.Scheduled};db.Appointments.Add(a);await db.SaveChangesAsync();db.Confirmations.Add(new Confirmation{AppointmentId=a.Id});}
  await db.SaveChangesAsync();
 }
}
