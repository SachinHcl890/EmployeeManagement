using EmployeeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id=1,
                Name="Vivek",
                Department="IT",
                Designation="Student",
                Salary=3000000
            },
            new Employee
            {
                Id=2,
                Name="Harshit",
                Department="IT",
                Designation="Student",
                Salary=4000000
            },
            new Employee
            {
                Id=3,
                Name="Devansh",
                Department="IT",
                Designation="Student",
                Salary=45000000
            },
        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }
        [HttpGet("id")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(employee);
        }
    }
}
