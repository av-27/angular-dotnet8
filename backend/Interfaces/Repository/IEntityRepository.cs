using Models;

namespace Interfaces.Repository
{
    public interface IEntityRepository<T> where T : class
    {
        List<T> GetAllEmployees();
        T GetEmployeeById(int id);
        void AddEmployee(T entity);
        T EditEmployee(T entity);
        void DeleteEmployee(int id);
    }
}
