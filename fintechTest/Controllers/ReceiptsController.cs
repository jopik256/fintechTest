using Microsoft.AspNetCore.Mvc;
using fintechTest.Services;
using fintechTest.Models.DTOs;

namespace fintechTest.Controllers
{
    [ApiController]
    [Route("receipts")]
    public class ReceiptsController : ControllerBase
    {
        private readonly IOperationService _service;

        public ReceiptsController(IOperationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] ReceiptRequest request)
        {
            try
            {
                await _service.ProcessReceiptAsync(request);
                return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}