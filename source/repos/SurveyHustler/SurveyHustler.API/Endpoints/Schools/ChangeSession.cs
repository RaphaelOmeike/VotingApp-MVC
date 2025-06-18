using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Schools.UpdateCurrentSession;
using SurveyHustler.Application.Features.Sessions.Update;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Schools;

internal sealed class ChangeSession : IEndpoint
{
    public sealed record Request(Guid CurrentSessionId);
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("schools/{id:guid}/change-session", async (
            Guid id,
            Request request,
            ICommandHandler<UpdateCurrentSessionCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateCurrentSessionCommand(id, request.CurrentSessionId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Schools);
    }
}