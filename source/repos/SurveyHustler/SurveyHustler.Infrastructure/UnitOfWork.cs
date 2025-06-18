using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Infrastructure.Implementations.Repositories;
using SurveyHustler.Infrastructure.Persistence.Contexts;

namespace SurveyHustler.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            CollegeRepository = new CollegeRepository(_context);
            ConditionRepository = new ConditionRepository(_context);
            CourseRepository = new CourseRepository(_context);
            DepartmentRepository = new DepartmentRepository(_context);
            PersonRepository = new PersonRepository(_context);
            PersonSurveyRepository = new PersonSurveyRepository(_context);
            PostgradRepository = new PostgradRepository(_context);
            SchoolRepository = new SchoolRepository(_context);
            SessionRepository = new SessionRepository(_context);
            SurveyRepository = new SurveyRepository(_context);
            TransactionRepository = new TransactionRepository(_context);
            UndergradRepository = new UndergradRepository(_context);
            UserRepository = new UserRepository(_context);
            WalletRepository = new WalletRepository(_context);
        }

        public ICollegeRepository CollegeRepository { get; private set; }
        public IConditionRepository ConditionRepository { get; private set; }
        public ICourseRepository CourseRepository { get; private set; }
        public IDepartmentRepository DepartmentRepository { get; private set; }

        public IPersonRepository PersonRepository { get; private set; }

        public IPersonSurveyRepository PersonSurveyRepository { get; private set; }

        public IPostgradRepository PostgradRepository { get; private set; }
        public ISchoolRepository SchoolRepository { get; private set; }
        public ISessionRepository SessionRepository { get; private set; }
        public ISurveyRepository SurveyRepository { get; private set; }

        public ITransactionRepository TransactionRepository { get; private set; }

        public IUndergradRepository UndergradRepository { get; private set; }

        public IUserRepository UserRepository { get; private set; }

        public IWalletRepository WalletRepository { get; private set; }

        public async Task Complete(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
