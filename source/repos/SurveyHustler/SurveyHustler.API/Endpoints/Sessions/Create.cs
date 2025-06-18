using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Sessions.Create;
using SurveyHustler.SharedKernel;
namespace SurveyHustler.API.Endpoints.Sessions;

internal sealed class Create : IEndpoint
{
    public sealed record Request(string Name, string? Description);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("sessions", async (
        Request request,
        ICommandHandler<CreateSessionCommand, Guid> handler,
        CancellationToken cancellationToken) =>
        {
            var command = new CreateSessionCommand(request.Name, request.Description);

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
    .WithTags(Tags.Sessions);
    }
}
