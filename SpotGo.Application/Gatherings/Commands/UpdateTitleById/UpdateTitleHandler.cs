using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Application.Gatherings.Commands.UpdateTitleById
{
    public sealed class UpdateTitleHandler : IRequestHandler<UpdateTitleCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTitleHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateTitleCommand command, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(command.gatheringId, ct);
            if (gathering == null) throw new GatheringNotFoundException("Gathering is not found");

            var title = Title.Create(command.Title);
            if (title.IsFailure) throw new DomainValidationException("Title cannot be null");

            var updatedTitle = gathering.UpdateTitle(command.userId, title.Value);
            if (updatedTitle.IsFailure) throw new DomainValidationException("New title is not valid");

            await _unitOfWork.SaveChangesAsync(ct);

        }
    }
}
