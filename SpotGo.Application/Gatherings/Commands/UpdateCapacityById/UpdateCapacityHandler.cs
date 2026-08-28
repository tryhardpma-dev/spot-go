using MediatR;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Gatherings.Commands.UpdateDescriptionById;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Application.Gatherings.Commands.UpdateCapacityById
{
    public sealed class UpdateCapacityHandler : IRequestHandler<UpdateCapacityCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCapacityHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateCapacityCommand command, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(command.gatheringId, ct);
            if (gathering is null) throw new GatheringNotFoundException("Gathering is not found");

            var capacity = Capacity.Create(command.capacity);
            if (capacity.IsFailure) throw new DomainValidationException("Capacity cannot be null");

            var updatedCapacity = gathering.UpdateCapacity(command.userId, capacity.Value);
            if (updatedCapacity.IsFailure) throw new DomainValidationException("New capacity is not valid");

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
