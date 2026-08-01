using fintechTest.Models.DTOs;
using fintechTest.Models.Entities;

namespace fintechTest.Services
{
    public interface IOperationService
    {
        Task<Operation> CreateOperationAsync(CreateOperationRequest request);
        Task<Operation?> GetOperationAsync(string operationId);
        Task<List<Event>> GetEventsAsync(string operationId);
        Task<Operation> SubmitOperationAsync(string operationId);
        Task ProcessReceiptAsync(ReceiptRequest request);
        Task ResumePendingOperationsAsync();
    }
}