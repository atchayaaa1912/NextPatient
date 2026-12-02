namespace NextPatient.Models;

public class Patient
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Clinic Clinic { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<QueueEntry> QueueEntries { get; set; } = new List<QueueEntry>();
}