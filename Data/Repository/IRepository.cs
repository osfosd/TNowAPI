using System.Linq.Expressions;

namespace TripNowAPI.Data.Repository
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T t);
        Task<ICollection<T>> GetAll();
        Task<T> GetByAsync(Expression<Func<T, bool>> match);
    }
}
