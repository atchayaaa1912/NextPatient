using NextPatient.Models;

namespace NextPatient.DTOs
{
    public class CheckInWalkInRequest
    {
        public int ClinicId { get; set; }
        public int DoctorId { get; set; }
        public int? PatientId { get; set; }

        // Used when registering a new patient on the spot during walk-in check-in
        public string? PatientFullName { get; set; }
        public string? PatientPhoneNumber { get; set; }
        public string? PatientEmail { get; set; }

        public QueueType QueueType { get; set; } = QueueType.WalkIn;
        public int PriorityRank { get; set; } = 0;
    }
}
