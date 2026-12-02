namespace NextPatient.DTOs
{
    public class CreateAppointmentRequest
    {
        public int ClinicId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public DateOnly ScheduledDate { get; set; }
        public TimeOnly? SlotTime { get; set; }
        public TimeOnly? WindowStart { get; set; }
        public TimeOnly? WindowEnd { get; set; }
        public string? Reason { get; set; }
    }
}
