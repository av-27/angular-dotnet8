using DBConnection;
using Interfaces;
using Models;

namespace Repository
{
    public class EmployeeRepository : IEmployee<Employee>
    {
        readonly EmployeeContext _employeeContext;
        public EmployeeRepository(EmployeeContext employeeContext)
        {
            _employeeContext = employeeContext;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = _employeeContext.Employees.ToList();
            return employees;
        }
    }
}
