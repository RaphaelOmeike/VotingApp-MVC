using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Sessions.Create
{
    public record CreateSessionCommand(
        string Name,
        string? Description) : ICommand<Guid>;
}
