using NextPatient.Models;

namespace NextPatient.DTOs;

public class AppointmentResponse
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly? SlotTime { get; set; }
    public TimeOnly? WindowStart { get; set; }
    public TimeOnly? WindowEnd { get; set; }
    public string? Reason { get; set; }
    public AppointmentStatus Status { get; set; }
}