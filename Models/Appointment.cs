namespace NextPatient.Models;

public enum AppointmentStatus
{
    Booked,
    CheckedIn,
    Completed,
    Cancelled,
    NoShow
}

public class Appointment
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly? SlotTime { get; set; }
    public TimeOnly? WindowStart { get; set; }
    public TimeOnly? WindowEnd { get; set; }
    public string? Reason { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

    public Clinic Clinic { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public QueueEntry? QueueEntry { get; set; }
}