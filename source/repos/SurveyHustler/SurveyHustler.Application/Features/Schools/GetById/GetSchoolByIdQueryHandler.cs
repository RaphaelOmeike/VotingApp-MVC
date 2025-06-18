using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Schools.GetById;

internal sealed class GetSchoolByIdQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetSchoolByIdQuery, SchoolResponse>
{
    public async Task<Result<SchoolResponse>> Handle(GetSchoolByIdQuery query, CancellationToken cancellationToken)
    {
        var school = await unitOfWork.SchoolRepository.GetAsync(x => x.Id == query.SchoolId, cancellationToken);
        if (school is null)
        {
            return Result.Failure<SchoolResponse>(DomainErrors.School.NotFound(query.SchoolId));
        }

        var response = new SchoolResponse(
            school.Id,
            school.ShortCode,
            school.Name,
            school.Colleges
            .Select(
                x => new CollegeResponse(
                    x.Id,
                    x.ShortCode,
                    x.Name))
            .ToList()
            );

        return response;
    }
}
