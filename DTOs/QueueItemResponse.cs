using NextPatient.Models;

namespace NextPatient.DTOs
{
    public class QueueItemResponse
    {
        public int QueueEntryId { get; set; }
        public string TrackingToken { get; set; } = string.Empty;
        public int Position { get; set; }
        public int EstimatedWaitMinutes { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhoneNumber { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        public QueueType QueueType { get; set; }
        public QueueStatus Status { get; set; }
        public int PriorityRank { get; set; }
        public DateTime CheckedInAt { get; set; }
        public DateTime? StartedAt { get; set; }
    }
}
