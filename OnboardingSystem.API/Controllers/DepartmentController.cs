using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Departments;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR")]

public class DepartmentController (IDepartmentService _departmentService,
                                   ILogger<DepartmentController> _logger) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAllDepartments()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllDepartments));

            var departments = await _departmentService.GetAllDepartmentsAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllDepartments));
            return Ok(departments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllDepartments));
            return StatusCode(500, "An error occurred while retrieving departments.");
        }
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<DepartmentDto>>> GetActiveDepartments()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveDepartments));

            var departments = await _departmentService.GetActiveDepartmentsAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveDepartments));
            return Ok(departments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveDepartments));
            return StatusCode(500, "An error occurred while retrieving active departments.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartmentById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDepartmentById));

            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                _logger.LogWarning("Department with id {Id} not found", id);
                return NotFound($"Department with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetDepartmentById));
            return Ok(department);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDepartmentById));
            return StatusCode(500, "An error occurred while retrieving the department.");
        }
    }

    [HttpGet("name/{name}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartmentByName(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDepartmentByName));

            var department = await _departmentService.GetDepartmentByNameAsync(name);
            if (department == null)
            {
                _logger.LogWarning("Department with name {Name} not found", name);
                return NotFound($"Department with name {name} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetDepartmentByName));
            return Ok(department);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDepartmentByName));
            return StatusCode(500, "An error occurred while retrieving the department.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] CreateDepartmentDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateDepartment));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateDepartment");
                return BadRequest(ModelState);
            }

            var department = await _departmentService.CreateDepartmentAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateDepartment));
            return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, department);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(CreateDepartment));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateDepartment));
            return StatusCode(500, "An error occurred while creating the department.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DepartmentDto>> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateDepartment));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateDepartment");
                return BadRequest(ModelState);
            }

            var department = await _departmentService.UpdateDepartmentAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateDepartment));
            return Ok(department);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Department not found in {MethodName}", nameof(UpdateDepartment));
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(UpdateDepartment));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateDepartment));
            return StatusCode(500, "An error occurred while updating the department.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDepartment(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteDepartment));

            var deleted = await _departmentService.DeleteDepartmentAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Department with id {Id} not found for deletion", id);
                return NotFound($"Department with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteDepartment));
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(DeleteDepartment));
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteDepartment));
            return StatusCode(500, "An error occurred while deleting the department.");
        }
    }

    [HttpGet("check-name/{name}")]
    public async Task<ActionResult<bool>> CheckNameExists(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckNameExists));

            var exists = await _departmentService.CheckIfNameExistsAsync(name);

            _logger.LogInformation("End: {MethodName}", nameof(CheckNameExists));
            return Ok(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckNameExists));
            return StatusCode(500, "An error occurred while checking name existence.");
        }
    }
}



