using CSharpFunctionalExtensions;
using MediatR;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Gatherings.ValueObjects;
using SpotGo.Domain.Gatherings;

namespace SpotGo.Application.Gatherings.Commands.CreateGathering
{
    public sealed class CreateGatheringHandler : IRequestHandler<CreateGatheringCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGatheringRepository _gatheringRepository;

        public CreateGatheringHandler(IUnitOfWork unitOfWork, IGatheringRepository gatheringRepository)
        {
            _unitOfWork = unitOfWork;
            _gatheringRepository = gatheringRepository;
        }

        public async Task<Guid> Handle(CreateGatheringCommand command, CancellationToken ct)
        {
            var title = EnsureSuccess(Title.Create(command.Title));
            var description = EnsureSuccess(Description.Create(command.Description));
            var capacity = EnsureSuccess(Capacity.Create(command.Capacity));
            var geoPosition = EnsureSuccess(GeoPosition.Create(command.Latitude, command.Longitude));
            var gatheringPeriod = EnsureSuccess(DateTimeRange.Create(command.StartDate, command.EndDate));

            var gathering = EnsureSuccess(Gathering.Create(command.creatorId,
                                                            title,
                                                            description,
                                                            capacity,
                                                            geoPosition,
                                                            gatheringPeriod));

            await _gatheringRepository.AddGatheringAsync(gathering, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return gathering.Id;
        }

        private static T EnsureSuccess<T>(Result<T> result)
        {
            if (result.IsFailure)
            {
                throw new DomainValidationException($"Error in Domain Validation -> {result.Error}");
            }

            return result.Value;
        }



    }
}
