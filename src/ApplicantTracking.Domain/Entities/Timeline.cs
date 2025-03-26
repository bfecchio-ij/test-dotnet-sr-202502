using System;

namespace ApplicantTracking.Domain.Entities
{
    public class Timeline
    {
        public int EventId { get; set; }
        public int IdCandidate { get; set; }
        public string EventType { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }

        public Timeline(int idCandidate, string eventType, string description)
        {
            IdCandidate = idCandidate;
            EventType = eventType;
            Description = description;
            Timestamp = DateTime.UtcNow;
        }
    }
}
