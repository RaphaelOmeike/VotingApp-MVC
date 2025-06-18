using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Sessions.Update
{
    internal sealed class UpdateSessionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<UpdateSessionCommand>
    {
        public async Task<Result> Handle(UpdateSessionCommand command, CancellationToken cancellationToken)
        {
            var session = await unitOfWork.SessionRepository.GetAsync(x => x.Id == command.SessionId, cancellationToken);
            if (session is null)
            {
                return Result.Failure(DomainErrors.Session.NotFound(command.SessionId));
            }

            session.UpdateSession(command.Name, command.Description);

            unitOfWork.SessionRepository.Update(session);

            await unitOfWork.Complete();

            return Result.Success();
        }
    }
}
