using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Sessions.Delete
{
    public sealed record DeleteSessionCommand(Guid SessionId) : ICommand;
}
