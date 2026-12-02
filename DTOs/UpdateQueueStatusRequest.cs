using NextPatient.Models;

namespace NextPatient.DTOs
{
    public class UpdateQueueStatusRequest
    {
        public QueueStatus Status { get; set; }
        public int? PriorityRank { get; set; }
    }
}
