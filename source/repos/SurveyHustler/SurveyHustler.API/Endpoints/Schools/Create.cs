using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Schools.Create;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Schools;

internal sealed class Create : IEndpoint
{
    public sealed record Request(string ShortCode, string Name, string? Description, string EmailDomain, Guid CurrentSessionId);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("schools", async (
        Request request,
        ICommandHandler<CreateSchoolCommand, Guid> handler,
        CancellationToken cancellationToken) =>
        {
            var command = new CreateSchoolCommand(request.ShortCode, request.Name, request.Description, request.EmailDomain, request.CurrentSessionId);

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Schools);
    }
}

