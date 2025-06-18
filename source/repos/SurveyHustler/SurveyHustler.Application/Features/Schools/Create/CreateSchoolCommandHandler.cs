using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

//signalr for stats like for each school: dept, ug, pg, lecturer, college, course population/number

namespace SurveyHustler.Application.Features.Schools.Create;

internal class CreateSchoolCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<CreateSchoolCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateSchoolCommand command, CancellationToken cancellationToken)
    {
        var sessionExists = await unitOfWork.SessionRepository.ExistsAsync(x => x.Id == command.CurrentSessionId, cancellationToken);

        if (!sessionExists)
        {
            return Result.Failure<Guid>(DomainErrors.Session.NotFound(command.CurrentSessionId));
        }

        var nameExists = await unitOfWork.SchoolRepository
            .ExistsAsync(
            x => x.Name.Trim().ToLower() == command.Name.Trim().ToLower(),
            cancellationToken);

        //x.Name.Equals(command.Name, StringComparison.OrdinalIgnoreCase)
        if (nameExists)
        {
            return Result.Failure<Guid>(DomainErrors.School.NameAlreadyInUse(command.Name));
        }

        var school = School.Create(command.ShortCode,
            command.Name,
            command.Description,
            command.EmailDomain,
            command.CurrentSessionId);

        await unitOfWork.SchoolRepository.CreateAsync(school, cancellationToken);

        await unitOfWork.Complete();

        return school.Id;
    }
}
