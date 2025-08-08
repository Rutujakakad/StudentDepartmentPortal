using DepartmentPortal.DTOs;
using DepartmentPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController
    {
       
        private readonly EmployeeService _service;

        public EmployeeController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _service = new EmployeeService(connectionString);
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var result = _service.GetEmployees();
            return new OkObjectResult(result);

        }

        [HttpPost("save")]
        public IActionResult SaveEmployee([FromBody] EmployeeRequest request)
        {
            _service.AddOrEditEmployee(request);
            return new OkObjectResult(new { message = "Operation successful" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _service.DeleteEmployee(id);
            return new OkObjectResult(new { message = "Deleted successfully" });
        }
    }

}

