namespace NextPatient.Models;

public class Clinic
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public TimeOnly OpeningTime { get; set; }
    public TimeOnly ClosingTime { get; set; }
    public int DefaultConsultationMinutes { get; set; } = 15;

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<QueueEntry> QueueEntries { get; set; } = new List<QueueEntry>();
    
    public string LoginEmail { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}