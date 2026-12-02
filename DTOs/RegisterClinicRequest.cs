namespace NextPatient.DTOs
{
    public class RegisterClinicRequest
    {
        public string Name { get; set; } = string.Empty;
        public string LoginEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
    }
}
