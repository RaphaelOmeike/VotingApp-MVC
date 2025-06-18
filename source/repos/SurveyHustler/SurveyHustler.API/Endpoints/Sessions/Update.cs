using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Sessions.Update;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Sessions;

public class Update : IEndpoint
{
    public sealed record Request(string Name, string? Description);
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("sessions/{id:guid}", async (
            Guid id,
            Request request,
            ICommandHandler<UpdateSessionCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateSessionCommand(id, request.Name, request.Description);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Sessions);
    }
}
