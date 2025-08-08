using DepartmentPortal.DTOs;
using DepartmentPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentPortal.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _service = new DepartmentService(connectionString);
        }

        [HttpGet]
        public IActionResult GetDepartments()
        {
            var result = _service.GetDepartments();
            return Ok(result);
        }

        [HttpPost("save")]
        public IActionResult SaveDepartment([FromBody] DepartmentRequest request)
        {
            _service.AddOrEditDepartment(request);
            return Ok(new { message = "Operation successful" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            _service.DeleteDepartment(id);
            return Ok(new { message = "Deleted successfully" });
        }
    }

}

