using fintechTest.Models.DTOs;
using fintechTest.Models.Entities;
using fintechTest.Data;
using Microsoft.EntityFrameworkCore;

namespace fintechTest.Services
{
    public class OperationService : IOperationService
    {
        private readonly AppDbContext _context;
        private readonly IProviderClient _providerClient;
        private readonly ILogger<OperationService> _logger;

        public OperationService(
            AppDbContext context,
            IProviderClient providerClient,
            ILogger<OperationService> logger)
        {
            _context = context;
            _providerClient = providerClient;
            _logger = logger;
        }

        public async Task<Operation> CreateOperationAsync(CreateOperationRequest request)
        {
            var existing = await _context.Operations
                .FirstOrDefaultAsync(o => o.OperationId == request.OperationId);

            if (existing != null)
                throw new InvalidOperationException("Operation already exists");

            var operation = new Operation
            {
                OperationId = request.OperationId,
                Amount = request.Amount,
                Currency = request.Currency,
                Description = request.Description,
                Status = "CREATED",
                CreatedAt = DateTime.UtcNow
            };

            _context.Operations.Add(operation);

            await _context.SaveChangesAsync();

            var evt = new Event
            {
                OperationIdFK = operation.Id,
                Type = "CREATED",
                FromStatus = null,
                ToStatus = "CREATED",
                Message = "Operation created",
                OccurredAt = DateTime.UtcNow
            };
            _context.Events.Add(evt);

            await _context.SaveChangesAsync();

            return operation;
        }

        public async Task<Operation?> GetOperationAsync(string operationId)
        {
            return await _context.Operations
                .FirstOrDefaultAsync(o => o.OperationId == operationId);
        }

        public async Task<List<Event>> GetEventsAsync(string operationId)
        {
            var operation = await _context.Operations
                .FirstOrDefaultAsync(o => o.OperationId == operationId);

            if (operation == null)
                return new List<Event>();

            return await _context.Events
                .Where(e => e.OperationIdFK == operation.Id)
                .OrderBy(e => e.OccurredAt)
                .ToListAsync();
        }

        public async Task<Operation> SubmitOperationAsync(string operationId)
        {
            var operation = await _context.Operations
                .FirstOrDefaultAsync(o => o.OperationId == operationId);

            if (operation == null)
                throw new Exception("Operation not found");

            if (operation.Status != "CREATED")
                return operation;

            operation.Status = "PROCESSING";
            operation.UpdatedAt = DateTime.UtcNow;

            var evt = new Event
            {
                OperationIdFK = operation.Id,
                Type = "SUBMITTED",
                FromStatus = "CREATED",
                ToStatus = "PROCESSING",
                Message = "Operation submitted",
                OccurredAt = DateTime.UtcNow
            };
            _context.Events.Add(evt);

            await _context.SaveChangesAsync();

            _ = Task.Run(async () => await SendToProviderAsync(operation));

            return operation;
        }

        private async Task SendToProviderAsync(Operation operation)
        {
            try
            {
                var response = await _providerClient.SendPaymentAsync(
                    operation.OperationId,
                    operation.Amount,
                    operation.Currency);

                if (!string.IsNullOrEmpty(response.ProviderPaymentId))
                {
                    operation.ProviderPaymentId = response.ProviderPaymentId;
                    operation.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment for {OperationId}", operation.OperationId);
            }
        }

        public async Task ProcessReceiptAsync(ReceiptRequest request)
        {
            var operation = await _context.Operations
                .FirstOrDefaultAsync(o => o.OperationId == request.OperationId);

            if (operation == null)
                throw new Exception("Operation not found");

            if (operation.Status == "COMPLETED" || operation.Status == "REJECTED")
                return;

            if (!string.IsNullOrEmpty(operation.ProviderPaymentId) &&
                operation.ProviderPaymentId != request.ProviderPaymentId)
            {
                throw new Exception("ProviderPaymentId mismatch");
            }

            if (string.IsNullOrEmpty(operation.ProviderPaymentId))
            {
                operation.ProviderPaymentId = request.ProviderPaymentId;
            }

            var oldStatus = operation.Status;
            operation.Status = request.Result;
            operation.UpdatedAt = DateTime.UtcNow;

            var evt = new Event
            {
                OperationIdFK = operation.Id,
                Type = request.Result,
                FromStatus = oldStatus,
                ToStatus = request.Result,
                Message = request.Message,
                OccurredAt = request.OccurredAt
            };
            _context.Events.Add(evt);

            await _context.SaveChangesAsync();
        }

        public async Task ResumePendingOperationsAsync()
        {
            var pending = await _context.Operations
                .Where(o => o.Status == "PROCESSING")
                .ToListAsync();

            foreach (var op in pending)
            {
                _logger.LogInformation("Resuming operation {OperationId}", op.OperationId);
                _ = Task.Run(async () => await SendToProviderAsync(op));
            }
        }
    }
}