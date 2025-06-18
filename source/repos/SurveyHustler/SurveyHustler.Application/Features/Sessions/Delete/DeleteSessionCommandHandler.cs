using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Sessions.Delete
{
    internal sealed class DeleteSessionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteSessionCommand>
    {
        public async Task<Result> Handle(DeleteSessionCommand command, CancellationToken cancellationToken)
        {
            var session = await unitOfWork.SessionRepository.GetAsync(x => x.Id == command.SessionId, cancellationToken);
            if (session is null)
            {
                return Result.Failure(DomainErrors.Session.NotFound(command.SessionId));
            }

            unitOfWork.SessionRepository.Delete(session);
            await unitOfWork.Complete();

            return Result.Success(session);
        }
    }
}
