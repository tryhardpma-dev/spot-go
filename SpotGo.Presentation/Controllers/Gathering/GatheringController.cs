using Microsoft.AspNetCore.Mvc;
using MediatR;
using SpotGo.Application.Gatherings.Queries.GetGatheringById;
using SpotGo.Application.Gatherings.Commands.CreateGathering;

namespace SpotGo.Presentation.Controllers.Gathering
{
    [ApiController]
    [Route("api/gatherings")]
    public sealed class GatheringController : ControllerBase
    {
        private readonly ISender _sender;

        public GatheringController(ISender sender)
        {
            _sender = sender;
        }
    


        [HttpGet("{gatheringId}")]
        public async Task<ActionResult> GetGathering([FromRoute] Guid gatheringId, CancellationToken ct)
        {
            var query = new GetGatheringRequest(gatheringId);
            var gathering = await _sender.Send(query, ct);

            return Ok(gathering);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateGathering([FromBody] CreateGatheringRequest request, CancellationToken ct)
        {
            var creatorId = this.
            var gatheringId = await _sender.Send(request, ct);
            return CreatedAtAction(nameof(Gathering), "Gathering", new { gatheringId }, new { Id = gatheringId });

        }
    }
} 
