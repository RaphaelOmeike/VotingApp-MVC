using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Schools.UpdateCurrentSession
{
    internal sealed class UpdateCurrentSessionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<UpdateCurrentSessionCommand>
    {
        public async Task<Result> Handle(UpdateCurrentSessionCommand command, CancellationToken cancellationToken)
        {
            var sessionExists = await unitOfWork.SessionRepository.ExistsAsync(x => x.Id == command.CurrentSessionId, cancellationToken);

            if (!sessionExists)
            {
                return Result.Failure<Guid>(DomainErrors.Session.NotFound(command.CurrentSessionId));
            }
            var school = await unitOfWork.SchoolRepository.GetAsync(
                x => x.Id == command.SchoolId, 
                cancellationToken);

            if (school is null)
            {
                return Result.Failure<Guid>(DomainErrors.School.NotFound(command.SchoolId));
            }

            school.UpdateCurrentSession(command.CurrentSessionId);
            unitOfWork.SchoolRepository.Update(school);
            await unitOfWork.Complete();
            return Result.Success();
        }
    }
}
