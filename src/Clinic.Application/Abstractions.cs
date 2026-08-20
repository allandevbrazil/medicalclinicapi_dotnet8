using Clinic.Domain;
namespace Clinic.Application;
public interface IJwtTokenService { AuthResponse Create(User user); }
public interface IWhatsAppService { Task SendAppointmentConfirmationAsync(Appointment appointment,CancellationToken ct); }
public interface IClinicDb { Microsoft.EntityFrameworkCore.DbSet<User> Users {get;} Microsoft.EntityFrameworkCore.DbSet<Doctor> Doctors {get;} Microsoft.EntityFrameworkCore.DbSet<Patient> Patients {get;} Microsoft.EntityFrameworkCore.DbSet<Appointment> Appointments {get;} Microsoft.EntityFrameworkCore.DbSet<Confirmation> Confirmations {get;} Task<int> SaveChangesAsync(CancellationToken ct=default); }
