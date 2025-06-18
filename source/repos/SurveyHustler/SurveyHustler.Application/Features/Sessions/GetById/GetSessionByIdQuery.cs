using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Sessions.GetById
{
    public sealed record GetSessionByIdQuery(Guid SessionId) : IQuery<SessionResponse>;
}
