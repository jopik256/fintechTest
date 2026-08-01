namespace fintechTest.Models.Entities
{
    public class Operation
    {
        public int Id { get; set; }
        public string OperationId { get; set; } = string.Empty;
        public string Amount {  get; set; } = string.Empty;
        public string Currency { get; set; } = "RUB";
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "CREATED";
        public string ProviderPaymentId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}

