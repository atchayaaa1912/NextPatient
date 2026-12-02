namespace NextPatient.Models;

public enum QueueType
{
    Appointment,
    WalkIn,
    Emergency
}

public enum QueueStatus
{
    Waiting,
    InConsultation,
    Done,
    NoShow,
    Hold
}

public class QueueEntry
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public int? AppointmentId { get; set; }

    // Unguessable public token for patient live queue links
    public string TrackingToken { get; set; } = Guid.NewGuid().ToString("N");

    public QueueType QueueType { get; set; } = QueueType.WalkIn;
    public QueueStatus Status { get; set; } = QueueStatus.Waiting;
    public int PriorityRank { get; set; } = 0;

    public DateTime CheckedInAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Clinic Clinic { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Appointment? Appointment { get; set; }
}