using SurveyHustler.API.Extensions;
using SurveyHustler.API.Infrastructure;
using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Features.Sessions.GetById;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.API.Endpoints.Sessions;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("sessions/{id:guid}", async (
            Guid id,
            IQueryHandler<GetSessionByIdQuery, SessionResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetSessionByIdQuery(id);

            Result<SessionResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Sessions);
    }
}
