using MediatR;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Gatherings.Commands.UpdateTitleById;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Application.Gatherings.Commands.UpdateDescriptionById
{
    public sealed class UpdateDescriptionHandler : IRequestHandler<UpdateDescriptionCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDescriptionHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateDescriptionCommand command, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(command.gatheringId, ct);
            if (gathering == null) throw new GatheringNotFoundException("Gathering is not found");

            var description = Description.Create(command.description);
            if (description.IsFailure) throw new DomainValidationException("Description cannot be null");

            var updatedDescription = gathering.UpdateDescription(command.userId, description.Value);
            if (updatedDescription.IsFailure) throw new DomainValidationException("New description is not valid");

            await _unitOfWork.SaveChangesAsync(ct);
        }

    }
}
