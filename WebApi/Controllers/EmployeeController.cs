using Application.DTOs;
using Application.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IEmployeeService employeeService, UserManager<IdentityUser> userManager, ILogger<EmployeeController> logger, RoleManager<IdentityRole> roleManager)
        {
            _employeeService = employeeService;
            _userManager = userManager;
            _logger = logger;
            _roleManager = roleManager;
        }

        [HttpGet]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var employees = await _employeeService.GetAllAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving employees: {ex.Message}");
                return StatusCode(500, "An error occurred while retrieving employees.");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var employee = await _employeeService.GetByIdAsync(id);       //check emp exists 
                if (employee == null)
                {
                    _logger.LogWarning($"Employee with ID {id} not found.");
                    return NotFound();
                }
                return Ok(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving employee {id}: {ex.Message}");
                return StatusCode(500, "An error occurred while retrieving the employee.");
            }
        }

        //[HttpGet("me")]      // if employee want  to then it ask for the user name and the password 
        //[Authorize(Policy = "Employee")]  //Employee probelm still
        //public async Task<IActionResult> GetCurrentEmployee()
        //{
        //    try
        //    {
        //        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        //        if (string.IsNullOrEmpty(email))
        //        {
        //            _logger.LogWarning("No email found in the userr claims");
        //            return NotFound("Employee not found..");
        //        }

        //        var employee = await _employeeService.GetByEmailAsync(email);
        //        if (employee == null)
        //        {
        //            _logger.LogWarning($"Employee not found..");
        //            return NotFound("Employee not found..");
        //        }
        //        return Ok(employee);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error ertrieving current employee:{ex.Message}");
        //        return StatusCode(500, "An error occurred while retrieving the employee..");
        //    }



        //}

        [HttpPost]
        [Authorize(Policy = "Admin")]       //admin create the acccount of the employee 
        public async Task<IActionResult> Create([FromBody] EmployeeDto dto)
        {
            if (dto == null)
                return BadRequest("Employee data is required.");

            try
            {
                await _employeeService.AddAsync(dto);
                return CreatedAtAction(nameof(Create) ,new {id=dto.Id} ,dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);

            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error:{ex.Message}");
            }


        }
        [HttpPut("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeDto dto)
        {
            if (dto == null)
                return BadRequest("Employee data is required..");
            try
            {
                await _employeeService.UpdateAsync(id, dto);
                return NoContent();

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (OperationCanceledException ex)
            {
                return BadRequest(ex.Message);

            }

            catch(Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, $"Internal server error :{innerMessage}");
            }

        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _employeeService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Employee not found: {ex.Message}");
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Deletion failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting employee {id}: {ex.Message}");
                return StatusCode(500, "An error occurred while deleting the employee.");
            }
        }


    }
}
