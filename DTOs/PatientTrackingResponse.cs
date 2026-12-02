using NextPatient.Models;

namespace NextPatient.DTOs
{
    public class PatientTrackingResponse
    {
        public string TrackingToken { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public QueueStatus Status { get; set; }
        public int PositionInQueue { get; set; }
        public int EstimatedWaitMinutes { get; set; }
    }
}
