using Interfaces;
using Models;
using Repository;
using Services.DTOs;

namespace Services
{
    public class EmployeeService : IEmployee<EmployeeDto>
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
                   Email= employee.Email,
                   Number = employee.Number    
                };
                employeeDtos.Add(dto);
            }

            return employeeDtos;
        }
    }
}
