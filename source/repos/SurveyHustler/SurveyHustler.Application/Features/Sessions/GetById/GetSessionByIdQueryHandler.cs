using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Sessions.GetById
{
    internal class GetSessionByIdQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetSessionByIdQuery, SessionResponse>
    {
        public async Task<Result<SessionResponse>> Handle(GetSessionByIdQuery query, CancellationToken cancellationToken)
        {
            var session = await unitOfWork.SessionRepository
                .GetByIdWithSchoolAsync(query.SessionId, cancellationToken);

            if (session is null)
            {
                return Result.Failure<SessionResponse>(DomainErrors.Session.NotFound(query.SessionId));
            }

            var response = new SessionResponse(
                session.Id,
                session.Name,
                session.Description,
                session
                .Schools
                .Select(x => new SchoolResponse(
                    x.Id,
                    $"{x.ShortCode.ToUpper()} - {x.Name}"))
                .ToList());

            return response;
        }
    }
}
