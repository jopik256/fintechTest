namespace fintechTest.Models.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public int OperationIdFK { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? FromStatus { get; set; }
        public string ToStatus { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}