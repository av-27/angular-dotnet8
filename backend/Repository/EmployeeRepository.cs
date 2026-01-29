using DBConnection;
using Interfaces;
using Interfaces.Repository;
using Models;
using System.ComponentModel.DataAnnotations;

namespace Repository
{
    public class EmployeeRepository : IEntityRepository<Employee>
    {
        readonly EmployeeContext _employeeContext;
        public EmployeeRepository(EmployeeContext employeeContext)
        {
            _employeeContext = employeeContext;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = _employeeContext.Employees.Where(emp => emp.isActive == true).ToList();
            return employees;
        }

        public void AddEmployee(Employee entity)
        {
            _employeeContext.Employees.Add(entity);
            _employeeContext.SaveChanges();
        }

        public Employee GetEmployeeById(int id)
        {
           var emp =  _employeeContext.Employees.FirstOrDefault(e => e.Id == id && e.isActive == true);
           return emp ?? new Employee();  
        }

        public Employee EditEmployee(Employee entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteEmployee(int id)
        {
            var emp = _employeeContext.Employees.Find(id);
           emp.isActive = false;

            _employeeContext.Employees.Update(emp);
            _employeeContext.SaveChanges(); 

        }
    }
}
