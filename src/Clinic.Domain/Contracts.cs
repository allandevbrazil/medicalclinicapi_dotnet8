namespace Clinic.Domain;
public record PagedResult<T>(IReadOnlyList<T> Items,int Page,int PageSize,long TotalCount){public int TotalPages => (int)Math.Ceiling(TotalCount/(double)PageSize);}
public record LoginRequest(string Email,string Password);
public record AuthResponse(string AccessToken,DateTime ExpiresAtUtc,string Role,string UserId,string Name);
public record CreateDoctorRequest(string Name,string Email,string Password,string Crm,string Specialty,string Phone);
public record CreatePatientRequest(string Name,string Email,string Password,DateOnly BirthDate,string Phone,string? Document);
public record CreateAppointmentRequest(Guid DoctorId,Guid PatientId,DateTime StartsAtUtc,DateTime EndsAtUtc,string? Notes);
public record UpdateAppointmentStatusRequest(AppointmentStatus Status,string? Notes);
public record DoctorQuery(string? Search,string? Specialty,int Page=1,int PageSize=10);
public record PatientQuery(string? Search,int Page=1,int PageSize=10);
public record AppointmentQuery(Guid? DoctorId,Guid? PatientId,AppointmentStatus? Status,DateTime? FromUtc,DateTime? ToUtc,int Page=1,int PageSize=10);
public record ConfirmRequest(ConfirmationStatus Status);
