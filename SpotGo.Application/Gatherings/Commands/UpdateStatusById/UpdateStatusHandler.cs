using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Gatherings;
using SpotGo.Application.Common.Exceptions;

namespace SpotGo.Application.Gatherings.Commands.UpdateStatusById
{
    public sealed class UpdateStatusHandler : IRequestHandler<UpdateStatusCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateStatusHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateStatusCommand command, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(command.gatheringId, ct);

            if (gathering == null) throw new GatheringNotFoundException("Gathering is not found");

            var result = gathering.CancelGathering(command.userId);

            if (result.IsFailure) throw new DomainValidationException(result.Error);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
