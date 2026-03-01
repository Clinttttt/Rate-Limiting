using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimiting.Api.Entity;
using RateLimiting.Api.Services;

namespace RateLimiting.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrudController(CrudService service) : ControllerBase
    {
      
        [HttpPost("Create")]
        [EnableRateLimiting("strict")]
        public async Task<IActionResult> Create([FromBody] Human request, CancellationToken cancellationToken)
        {
            var result = await service.Create(request, cancellationToken);

            if (!result)
                return BadRequest("Invalid request");

            return Ok("Created successfully");
        }

        [HttpGet("List")]
        [EnableRateLimiting("strict")]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var result = await service.List(cancellationToken);
            return Ok(result);
        }

   
        [HttpGet("Get{id:guid}")]
        [EnableRateLimiting("strict")]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        {
            var result = await service.Get(id, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("Delete{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await service.Delete(id, cancellationToken);

            if (!result)
                return NotFound();

            return Ok("Deleted successfully");
        }
    }
}