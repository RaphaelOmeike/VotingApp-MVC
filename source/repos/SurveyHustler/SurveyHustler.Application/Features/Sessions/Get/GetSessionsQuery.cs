using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Sessions.Get
{
    public sealed record GetSessionsQuery : IQuery<List<SessionResponse>>;
}
