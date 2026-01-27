using Microsoft.AspNetCore.Mvc;
using Services;
using Services.DTOs;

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
        public List<EmployeeDto> GetEmployee()
        {
            return _employeeService.GetAllEmployees();
        }
    }
}
