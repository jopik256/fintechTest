using System.Text;
using System.Text.Json;

namespace fintechTest.Services
{
    public class ProviderClient : IProviderClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProviderClient> _logger;

        public ProviderClient(HttpClient httpClient, ILogger<ProviderClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ProviderPaymentResponse> SendPaymentAsync(
            string operationId,
            string amount,
            string currency)
        {
            var request = new
            {
                operationId,
                amount,
                currency
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Remove("Idempotency-Key");
            _httpClient.DefaultRequestHeaders.Remove("X-Correlation-ID");
            _httpClient.DefaultRequestHeaders.Add("Idempotency-Key", operationId);
            _httpClient.DefaultRequestHeaders.Add("X-Correlation-ID", operationId);

            try
            {
                var response = await _httpClient.PostAsync("/payments", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    var result = JsonSerializer.Deserialize<ProviderPaymentResponse>(responseBody);
                    return result ?? new ProviderPaymentResponse();
                }

                _logger.LogWarning("Provider returned {StatusCode} for {OperationId}",
                    response.StatusCode, operationId);
                return new ProviderPaymentResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling provider for {OperationId}", operationId);
                throw;
            }
        }
    }
}