namespace Clinic.Domain;

public enum UserRole { Admin, Receptionist, Doctor, Patient }
public enum AppointmentStatus { Scheduled, Confirmed, Cancelled, Completed, NoShow }
public enum ConfirmationStatus { Pending, Confirmed, Cancelled, Expired }

public abstract class Entity { public Guid Id { get; set; } = Guid.NewGuid(); public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow; public DateTime? UpdatedAtUtc { get; set; } }
public sealed class User : Entity { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string PasswordHash { get; set; } = ""; public UserRole Role { get; set; } public bool IsActive { get; set; } = true; public Doctor? Doctor { get; set; } public Patient? Patient { get; set; } }
public sealed class Doctor : Entity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Crm { get; set; } = ""; public string Specialty { get; set; } = ""; public string Phone { get; set; } = ""; public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); }
public sealed class Patient : Entity { public Guid UserId { get; set; } public User User { get; set; } = null!; public DateOnly BirthDate { get; set; } public string Phone { get; set; } = ""; public string? Document { get; set; } public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); }
public sealed class Appointment : Entity { public Guid DoctorId { get; set; } public Doctor Doctor { get; set; } = null!; public Guid PatientId { get; set; } public Patient Patient { get; set; } = null!; public DateTime StartsAtUtc { get; set; } public DateTime EndsAtUtc { get; set; } public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled; public string? Notes { get; set; } public Confirmation? Confirmation { get; set; } }
public sealed class Confirmation : Entity { public Guid AppointmentId { get; set; } public Appointment Appointment { get; set; } = null!; public ConfirmationStatus Status { get; set; } = ConfirmationStatus.Pending; public DateTime? SentAtUtc { get; set; } public DateTime? RespondedAtUtc { get; set; } public string? WhatsAppMessageId { get; set; } }
