namespace fintechTest.Services
{
    public interface IProviderClient
    {
        Task<ProviderPaymentResponse> SendPaymentAsync(string operationId, string amount, string currency);
    }

    public class ProviderPaymentResponse
    {
        public string? ProviderPaymentId { get; set; }
        public string? Status { get; set; }
    }
}