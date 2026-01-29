using Interfaces;
using Interfaces.Service;
using Models;
using Repository;
using Services.DTOs;

namespace Services
{
    public class EmployeeService : IEntityService<EmployeeDto>
    {
        readonly EmployeeRepository _employeeRepository;
        public EmployeeService(EmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public List<EmployeeDto> GetAllEmployees()
        {
            List<EmployeeDto> employeeDtos = new();
            var employeeData = _employeeRepository.GetAllEmployees();

            foreach (var employee in employeeData)
            {
                EmployeeDto dto = new()
                {
                    Id = employee.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Gender = employee.Gender,
                    Email = employee.Email,
                    Number = employee.Number
                };
                employeeDtos.Add(dto);
            }

            return employeeDtos;
        }

        public void AddEmployee(EmployeeDto entity)
        {
            var employeeRequest = new Employee()
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Gender = entity.Gender,
                Email = entity.Email,
                Number = entity.Number,
                isActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
            };

            _employeeRepository.AddEmployee(employeeRequest);
        }

        public EmployeeDto? GetEmployeeById(int id)
        {
            var employee = _employeeRepository.GetEmployeeById(id);

            if (employee == null)
                return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Gender = employee.Gender,
                Email = employee.Email,
                Number = employee.Number
            }; 
        }

        public EmployeeDto EditEmployee(EmployeeDto entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteEmployee(int id)
        {
            _employeeRepository.DeleteEmployee(id); 
        }
    }
}
