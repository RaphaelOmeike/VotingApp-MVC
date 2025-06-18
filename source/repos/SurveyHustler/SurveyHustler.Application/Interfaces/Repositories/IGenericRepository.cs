using SurveyHustler.Application.Specifications;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> GetPagedResponseAsync(Expression<Func<T, bool>> predicate, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default); //not sure yet
        Task<int> GetCountAsync(CancellationToken cancellationToken = default);
        IQueryable<T> FindWithSpecificationPattern(ISpecification<T> specification);
        Task CreateAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        void Delete(T entity);
        //anything else special, use method hiding
    }
}
