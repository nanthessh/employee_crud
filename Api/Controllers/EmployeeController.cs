using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _emprepo;
        public EmployeeController(IEmployeeRepository emprepo)
        {
            _emprepo = emprepo;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllEmployeesAsync()
        {
            var emp = await _emprepo.GetAllEmployeesAsync();    
            if (emp == null)
            {
                return NoContent();
            }
            return Ok(emp);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetByIdEmployeeAsync(int id)
        {
            var emp = await _emprepo.GetByIdEmployeeAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult> CreateEmployeeAsync(EmployeeDto employeeDto)
        {
            var result = await _emprepo.CreateEmployeeAsync(employeeDto);
            if (result == 0)
            {
                return BadRequest();
            }
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            var result = await _emprepo.UpdateEmployeeAsync(employeeDto);
            if (result == 0)
            {
                return BadRequest();
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEmployeeAsync(int id)
        {
            var result = await _emprepo.DeleteEmployeeAsync(id);
            if (result == 0)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}