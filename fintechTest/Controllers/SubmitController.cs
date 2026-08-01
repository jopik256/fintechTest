using Microsoft.AspNetCore.Mvc;
using fintechTest.Services;

namespace fintechTest.Controllers
{
    [ApiController]
    [Route("operations")]
    public class SubmitController : ControllerBase
    {
        private readonly IOperationService _service;

        public SubmitController(IOperationService service)
        {
            _service = service;
        }

        [HttpPost("{id}/submit")]
        public async Task<IActionResult> Submit(string id)
        {
            var result = await _service.SubmitOperationAsync(id);

            if (result.Status == "PROCESSING")
                return Accepted(result);

            return Ok(result);
        }
    }
}