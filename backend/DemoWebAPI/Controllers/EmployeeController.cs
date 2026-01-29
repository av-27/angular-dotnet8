using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Models;
using Services;
using Services.DTOs;
using System.ComponentModel.DataAnnotations;

namespace DemoWebAPI.Controllers
{
    [Route("api/employee")]
    [ApiController]
    public class EmployeeController : Controller
    {
        readonly EmployeeService _employeeService;
        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public ResponseModel<List<EmployeeDto>> GetEmployee()
        {
            var listOfEmployee =  _employeeService.GetAllEmployees();

            if (listOfEmployee == null || listOfEmployee.Count == 0)
            {
                return new ResponseModel<List<EmployeeDto>>
                {
                    IsSuccess = false,
                    Message = "No employees found",
                    Data = null,
                };
            }
            else
            {
                return new ResponseModel<List<EmployeeDto>>
                {
                    IsSuccess = true,
                    Message = "Employee list fetched successfully",
                    Data = listOfEmployee,
                };
            }
        }

        [HttpGet("{id:int}")]
        public ResponseModel<EmployeeDto> GetEmployeeById(int id)
        {
            var emp = _employeeService.GetEmployeeById(id);

            if (emp == null)
            {
                return new ResponseModel<EmployeeDto>
                {
                    IsSuccess = false,
                    Message = "Employee not found",
                    Data = null,
                };
            }
            else
            {
                return new ResponseModel<EmployeeDto>
                {
                    IsSuccess = true,
                    Message = "Employee fetched successfully",
                    Data = emp,
                };
            }    
        } 

        [HttpPost]
        public void AddEmployee(EmployeeDto employee)
        {
            _employeeService.AddEmployee(employee);
        }

        [HttpPut]
        public ResponseModel<EmployeeDto> EditEmployee(EmployeeDto employee)
        {
            return null; 
        }

        [HttpDelete("{id:int}")]
        public void DeleteEmployee(int id)
        {
            _employeeService.DeleteEmployee(id);    
        }
    }
}
