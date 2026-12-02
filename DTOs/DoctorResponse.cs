namespace NextPatient.DTOs;

public class DoctorResponse
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int AverageConsultationMinutes { get; set; }
    public bool IsAvailable { get; set; }
}