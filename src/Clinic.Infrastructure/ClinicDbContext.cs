using Clinic.Application; using Clinic.Domain; using Microsoft.EntityFrameworkCore;
namespace Clinic.Infrastructure;
public sealed class ClinicDbContext(DbContextOptions<ClinicDbContext> options):DbContext(options),IClinicDb{
 public DbSet<User> Users=>Set<User>(); public DbSet<Doctor> Doctors=>Set<Doctor>(); public DbSet<Patient> Patients=>Set<Patient>(); public DbSet<Appointment> Appointments=>Set<Appointment>(); public DbSet<Confirmation> Confirmations=>Set<Confirmation>();
 protected override void OnModelCreating(ModelBuilder b){
  b.Entity<User>().HasIndex(x=>x.Email).IsUnique(); b.Entity<Doctor>().HasIndex(x=>x.Crm).IsUnique(); b.Entity<Patient>().HasIndex(x=>x.Document).IsUnique().HasFilter("\"Document\" IS NOT NULL");
  b.Entity<Doctor>().HasOne(x=>x.User).WithOne(x=>x.Doctor).HasForeignKey<Doctor>(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<Patient>().HasOne(x=>x.User).WithOne(x=>x.Patient).HasForeignKey<Patient>(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<Appointment>().HasOne(x=>x.Doctor).WithMany(x=>x.Appointments).HasForeignKey(x=>x.DoctorId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(x=>x.Patient).WithMany(x=>x.Appointments).HasForeignKey(x=>x.PatientId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasIndex(x=>new{x.DoctorId,x.StartsAtUtc}); b.Entity<Confirmation>().HasIndex(x=>x.AppointmentId).IsUnique();
 }
}
