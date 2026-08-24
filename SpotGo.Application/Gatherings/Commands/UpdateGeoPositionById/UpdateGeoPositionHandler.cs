using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Application.Gatherings.Commands.UpdateGeoPositionById
{
    public sealed class UpdateGeoPositionHandler : IRequestHandler<UpdateGeoPositionCommand>
    {
        private readonly IGatheringRepository _gatheringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGeoPositionHandler(IGatheringRepository gatheringRepository, IUnitOfWork unitOfWork)
        {
            _gatheringRepository = gatheringRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateGeoPositionCommand request, CancellationToken ct)
        {
            var gathering = await _gatheringRepository.GetTrackedGatheringByIdAsync(request.gatheringId, ct);
            if(gathering is null) throw new GatheringNotFoundException("Gathering is not found.");

            var geoPos = GeoPosition.Create(request.latitude, request.longitude);
            if(geoPos.IsFailure) throw new DomainValidationException("Geoposition data is not valid");

            var updatedGeoPos = gathering.UpdateGeoPosition(request.userId, geoPos.Value);
            if (updatedGeoPos.IsFailure) throw new DomainValidationException("Updated data is not valid");

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
