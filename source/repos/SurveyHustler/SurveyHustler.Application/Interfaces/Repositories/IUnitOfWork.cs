namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ICollegeRepository CollegeRepository { get; }
        IConditionRepository ConditionRepository { get; }
        ICourseRepository CourseRepository { get; }
        IDepartmentRepository DepartmentRepository { get; }
        IPersonRepository PersonRepository { get; }
        IPersonSurveyRepository PersonSurveyRepository { get; }
        IPostgradRepository PostgradRepository { get; }
        ISchoolRepository SchoolRepository { get; }
        ISessionRepository SessionRepository { get; }
        ISurveyRepository SurveyRepository { get; }
        ITransactionRepository TransactionRepository { get; }
        IUndergradRepository UndergradRepository { get; }
        IUserRepository UserRepository { get; }
        IWalletRepository WalletRepository { get; }

        Task Complete(CancellationToken cancellationToken = default);
    }
}
