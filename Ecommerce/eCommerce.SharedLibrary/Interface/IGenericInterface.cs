using eCommerce.SharedLibrary.Response;
using System.Collections;
using System.Linq.Expressions;
namespace eCommerce.SharedLibrary.Interface
{
    public interface IGenericInterface<T> where T : class
    {
        Task<ServiceResponse> CreateAsync(T entity);
        Task<ServiceResponse> UpdateAsync(T entity);
        Task<ServiceResponse> DeleteAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> FindByIdAsync(int id);

        Task<T> GetByAsync(Expression<Func<T, bool>> predicate);

    }
}
