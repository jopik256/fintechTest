using Microsoft.AspNetCore.Mvc;
using fintechTest.Services;
using fintechTest.Models.DTOs;

namespace fintechTest.Controllers
{
    [ApiController]
    [Route("operations")]
    public class OperationsController : ControllerBase
    {
        private readonly IOperationService _service;
        public OperationsController(IOperationService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOperationRequest request)
        {
            try
            {
                var result = await _service.CreateOperationAsync(request);
                return CreatedAtAction(nameof(Get), new { id = result.OperationId }, result);
            }
            catch (InvalidOperationException)
            {
                return Conflict(new { message = "Operation already exists" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _service.GetOperationAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("{id}/events")]
        public async Task<IActionResult> GetEvents(string id)
        {
            var result = await _service.GetEventsAsync(id);
            return Ok(result);
        }
    }
}