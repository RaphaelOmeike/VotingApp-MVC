using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Sessions.Get;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Sessions;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("sessions", async (
            IQueryHandler<GetSessionsQuery, List<SessionResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetSessionsQuery();

            Result<List<SessionResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Sessions);
    }
}
