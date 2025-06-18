using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Schools.GetById;

public sealed record GetSchoolByIdQuery(Guid SchoolId) : IQuery<SchoolResponse>;
