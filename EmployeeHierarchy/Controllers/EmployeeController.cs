using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeHierarchy.Repositories;

namespace EmployeeHierarchy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(EmployeeRepository repo) : ControllerBase
    {
        private readonly EmployeeRepository _repo = repo;

        [HttpGet("getEmployee/{id:int}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _repo.GetEmployeeHierarchyAsync(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }
    }
}
