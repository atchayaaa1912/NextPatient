namespace NextPatient.Models;

public class Doctor
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int AverageConsultationMinutes { get; set; } = 15;
    public bool IsAvailable { get; set; } = true;

    public Clinic Clinic { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<QueueEntry> QueueEntries { get; set; } = new List<QueueEntry>();
}