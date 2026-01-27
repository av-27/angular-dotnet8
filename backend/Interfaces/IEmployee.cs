using Models;

namespace Interfaces
{
    public interface IEmployee<TEntity>
    {
        List<TEntity> GetAllEmployees();
    }
}
