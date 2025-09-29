using Application.DTOs;
using Application.Repository.Interfaces;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        private readonly ILogger<AssignmentController> _logger;
        private readonly IEmployeeService _employeeService;
        public AssignmentController(IAssignmentService assignmentService, ILogger<AssignmentController> logger ,IEmployeeService employeeService)
        {
            _assignmentService = assignmentService;
            _logger = logger;
            _employeeService = employeeService;
        }

        [HttpGet]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var assignmennt = await _assignmentService.GetAllAsync();
                return Ok(assignmennt);

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving assignmentd :{ex.Message} ,StackTrace:{ex.StackTrace}");
                return StatusCode(500, "An Error occurred while retrieving assignments..");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var assignment = await _assignmentService.GetByIdAsync(id);
                return Ok(assignment);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Assignment not found:{ex.Message}");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving assignment {id}:{ex.Message} StackTrace:{ex.StackTrace}");
                return StatusCode(500, "An Error occurred whilw retrieving the assignment..");
            }
        }


        [HttpGet("employee/{employeeId}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            try
            {
                var assignments = await _assignmentService.GetByEmployeeIdAsync(employeeId);
                return Ok(assignments);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Employee not found :{ex.Message}");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving assignments for employee {employeeId}: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while retrieving assignments.");

            }
        }


        [HttpGet("accessory/{accessoryId}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetByAccessoryId(int accessoryId)
        {
            try
            {
                var assignment = await _assignmentService.GetByAccessoryIdAsync(accessoryId);
                return Ok(assignment);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Accessory not found :{ex.Message}");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving assignments for accessory {accessoryId}: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while retrieving assignments.");
            }
        }




        [HttpGet("active")]
        [Authorize(Policy = "Admin")]

        public async Task<IActionResult> GetActiveAssignments()
        {
            try
            {
                var assignments = await _assignmentService.GetActiveAssignmentsAsync();
                return Ok(assignments);

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving active assignments: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while retrieving active assignments.");

            }
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create([FromBody] AssignmentDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(",", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    _logger.LogWarning($"Invalid model state:{errors}");
                    return BadRequest(ModelState);
                }
                await _assignmentService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Creation failed: {ex.Message}");
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Creation failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Creation failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating assignment: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while creating the assignment.");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] AssignmentDto dto)
        {
            if(id!=dto.Id)
            {
                _logger.LogWarning($"ID mismatch: URL ID {id} does not match DTO ID {dto.Id}");
                return BadRequest("ID in URL must match ID in body.");
            }

            try
            {
                await _assignmentService.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Update failed: {ex.Message}");
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Update failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Update failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating assignment {id}: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while updating the assignment.");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete (int id)
        {
            try
            {
                await _assignmentService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Assignment not found: {ex.Message}");
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Deletion failed: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting assignment {id}: {ex.Message}, StackTrace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while deleting the assignment.");
            }

        }



















        //[HttpGet("my-assignments")]
        //[Authorize(Policy ="Admin")]
        //public async Task<IActionResult> GetMyAssignments()
        //{
        //    try
        //    {
        //        // Get the logged-in user's email from the JWT token
        //        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        //        if (string.IsNullOrEmpty(email))
        //            return Unauthorized("User email not found in token..");

        //        // Find the employee by email
        //        var employee = await _employeeService.GetAllAsync();
        //        var employees = employee.FirstOrDefault(e => e.Email == email);
        //        if(employees==null)
        //            return NotFound($"Employee with email {email} not found.");


        //        // Get assignments for the employee
        //        var assignments = await _assignmentService.GetByAccessoryIdAsync(employees.Id);
        //        return Ok(assignments);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error:{ex.Message}");
        //    }
        //}



    }
}
