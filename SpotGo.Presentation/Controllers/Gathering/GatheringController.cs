using Microsoft.AspNetCore.Mvc;
using MediatR;
using SpotGo.Application.Gatherings.Queries.GetGatheringById;
using SpotGo.Application.Gatherings.Commands.CreateGathering;
using SpotGo.Application.Gatherings.Commands.UpdateTitleById;
using SpotGo.Application.Gatherings.Commands.UpdateDescriptionById;
using SpotGo.Application.Gatherings.Commands.UpdateGeoPositionById;
using SpotGo.Application.Gatherings.Commands.UpdateCapacityById;
using SpotGo.Application.Gatherings.Commands.UpdateTimeRangeById;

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
            var creatorId = this.GetUserIdFromClaims();
            var command = new CreateGatheringCommand(creatorId,
                                                       request.Title,
                                                       request.Description,
                                                       request.Capacity,
                                                       request.Longitude,
                                                       request.Latitude,
                                                       request.StartDate,
                                                       request.EndDate);

            var gatheringId = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(Gathering), "Gathering", new { gatheringId }, new { Id = gatheringId });
        }

        [HttpPatch("me/{gatheringId}/title")]
        public async Task<IActionResult> UpdateTitle(Guid gatheringId, [FromBody] UpdateTitleRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateTitleCommand(userId, gatheringId, request.Title);

            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/{gatheringId}/description")]
        public async Task<IActionResult> UpdateDescription(Guid gatheringId, [FromBody] UpdateDescriptionRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateDescriptionCommand(userId, gatheringId, request.Description);

            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/{gatheringId}/geoposition")]
        public async Task<IActionResult> UpdateGeoPosition(Guid gatheringId, [FromBody] UpdateGeoPositionRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateGeoPositionCommand(userId, gatheringId, request.latitude, request.longitude);

            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/{gatheringId}/capacity")]
        public async Task<IActionResult> UpdateCapacity(Guid gatheringId, [FromBody] UpdateCapacityRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateCapacityCommand(userId, gatheringId, request.capacity);

            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/{gatheringId}/time-range")]
        public async Task<IActionResult> UpdateTimeRange(Guid gatheringId, [FromBody] UpdateTimeRangeRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateTimeRangeCommand(userId, gatheringId, request.start, request.end);

            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/{gatheringId}/cancel")]
        public async Task<IActionResult> CancelGathering(Guid gatheringId, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateStatusCommand(userId, gatheringId);
            await _sender.Send(command, ct);
            return NoContent();
        }
    }
} 
