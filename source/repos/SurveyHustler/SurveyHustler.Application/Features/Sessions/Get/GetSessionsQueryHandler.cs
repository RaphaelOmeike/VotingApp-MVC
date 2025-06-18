using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Sessions.Get
{
    internal class GetSessionsQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetSessionsQuery, List<SessionResponse>>
    {
        public async Task<Result<List<SessionResponse>>> Handle(GetSessionsQuery query, CancellationToken cancellationToken)
        {
            var sessions = await unitOfWork
                .SessionRepository.GetAllAsync();

            List<SessionResponse> response = sessions
                .Select(x => new SessionResponse(
                    x.Id,
                    x.Name,
                    x.Description))
                .ToList();

            return response;
        }
    }
}
