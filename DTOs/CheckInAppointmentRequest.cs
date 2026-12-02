namespace NextPatient.DTOs
{
    public class CheckInAppointmentRequest
    {
        public int AppointmentId { get; set; }
        public int PriorityRank { get; set; } = 0;
    }
}
