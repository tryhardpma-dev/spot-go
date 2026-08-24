using MediatR;

namespace SpotGo.Application.Gatherings.Commands.CreateGathering
{
    public sealed record CreateGatheringCommand(Guid creatorId,
                                                string Title,
                                                string Description,
                                                int Capacity,
                                                double Longitude,
                                                double Latitude,
                                                DateTime StartDate,
                                                DateTime EndDate
                                                ) : IRequest<Guid>;
    
}
