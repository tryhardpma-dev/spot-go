using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Application.Gatherings.Commands.UpdateTimeRangeById
{
    public sealed class UpdateTimeRangeHandler : IRequestHandler<UpdateTimeRangeCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTimeRangeHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }
        

        public async Task Handle(UpdateTimeRangeCommand command, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(command.gatheringId, ct);
            if (gathering == null) throw new GatheringNotFoundException("Gathering is not found.");

            var timePeriod = DateTimeRange.Create(command.start, command.end);
            if (timePeriod.IsFailure) throw new DomainValidationException("Date time range is not valid");

            var updatedTimePeriod = gathering.UpdateGatheringPeriod(command.userId, timePeriod.Value);
            if (updatedTimePeriod.IsFailure) throw new DomainValidationException("Updated value is not valid");

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
