using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Sessions.Delete;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Sessions;

internal sealed class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("sessions/{id:guid}", async (
            Guid id,
            ICommandHandler<DeleteSessionCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteSessionCommand(id);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Sessions);
    }
}
