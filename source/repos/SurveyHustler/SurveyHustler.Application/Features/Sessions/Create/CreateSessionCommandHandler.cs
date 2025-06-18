using SurveyHustler.Application.Abstractions.Messaging;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Domain.Errors;
using SurveyHustler.SharedKernel;

namespace SurveyHustler.Application.Features.Sessions.Create;

internal sealed class CreateSessionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<CreateSessionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateSessionCommand command, CancellationToken cancellationToken)
    {
        bool sessionExists = await unitOfWork.SessionRepository.ExistsAsync(x => x.Name == command.Name);

        if (sessionExists)
            return Result.Failure<Guid>(DomainErrors.Session.NameAlreadyInUse(command.Name));

        Session session = Session.Create(command.Name, command.Description);

        await unitOfWork.SessionRepository.CreateAsync(session);
        await unitOfWork.Complete();

        return session.Id;
    }
}
