namespace NextPatient.DTOs
{
    public class ClinicAuthResponse
    {
        public ClinicResponse Clinic { get; set; } = null!;
        public string Token { get; set; } = string.Empty; // JWT or signed session token once added
    }
}
