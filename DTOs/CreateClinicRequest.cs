namespace NextPatient.DTOs;

public class CreateClinicRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public int DefaultConsultationMinutes { get; set; } = 15;
}