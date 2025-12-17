using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Enums;
using System.Security.Claims;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;
using global::OnboardingSystem.Application.DTOs.EmployeeTasks;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeTaskController (IEmployeeTaskService _employeeTaskService ,
                                     ILogger<EmployeeTaskController> _logger) : ControllerBase
{
  
    [HttpGet]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<EmployeeTaskDto>>> GetAllEmployeeTasks()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllEmployeeTasks));


            var tasks = await _employeeTaskService.GetAllEmployeeTasksAsync();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                tasks = tasks.Where(t => t.EmployeeId == currentUserId).ToList();
            }



            _logger.LogInformation("End: {MethodName}", nameof(GetAllEmployeeTasks));
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllEmployeeTasks));
            return StatusCode(500, "An error occurred while retrieving employee tasks.");
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<EmployeeTaskDto>> GetEmployeeTaskById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetEmployeeTaskById));

            var task = await _employeeTaskService.GetEmployeeTaskByIdAsync(id);
            if (task == null)
            {
                _logger.LogWarning("EmployeeTask with id {Id} not found", id);
                return NotFound($"EmployeeTask with id {id} not found.");
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                if (task.EmployeeId != currentUserId)
                {
                    return Forbid("You are not allowed to access tasks of other employees.");
                }
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetEmployeeTaskById));
            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetEmployeeTaskById));
            return StatusCode(500, "An error occurred while retrieving the employee task.");
        }
    }

    [HttpGet("employee/{employeeId}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<EmployeeTaskDto>>> GetTasksByEmployee(int employeeId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByEmployee));

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                if (currentUserId != employeeId)
                {
                    return Forbid("You are not allowed to access tasks of other employees.");
                }
            }

            var tasks = await _employeeTaskService.GetTasksByEmployeeIdAsync(employeeId);

            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByEmployee));
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByEmployee));
            return StatusCode(500, "An error occurred while retrieving employee tasks.");
        }
    }

    [HttpGet("status/{status}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<EmployeeTaskDto>>> GetTasksByStatus(TaskStatus status)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByStatus));


            var tasks = await _employeeTaskService.GetTasksByStatusAsync(status);

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                tasks = tasks.Where(t => t.EmployeeId == currentUserId).ToList();
            }


            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByStatus));
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByStatus));
            return StatusCode(500, "An error occurred while retrieving employee tasks.");
        }
    }

    [HttpGet("template/{taskTemplateId}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<EmployeeTaskDto>>> GetTasksByTemplate(int taskTemplateId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByTemplate));

            var tasks = await _employeeTaskService.GetTasksByTaskTemplateIdAsync(taskTemplateId);

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                tasks = tasks.Where(t => t.EmployeeId == currentUserId).ToList();
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByTemplate));
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByTemplate));
            return StatusCode(500, "An error occurred while retrieving employee tasks.");
        }
    }

    [HttpGet("overdue")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<EmployeeTaskDto>>> GetOverdueTasks()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetOverdueTasks));

            var tasks = await _employeeTaskService.GetOverdueTasksAsync();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && User.IsInRole("Employee"))
            {
                var currentUserId = int.Parse(userIdClaim);
                tasks = tasks.Where(t => t.EmployeeId == currentUserId).ToList();
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetOverdueTasks));
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetOverdueTasks));
            return StatusCode(500, "An error occurred while retrieving overdue tasks.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "HR")]
    public async Task<ActionResult<EmployeeTaskDto>> CreateEmployeeTask([FromBody] CreateEmployeeTaskDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateEmployeeTask));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateEmployeeTask");
                return BadRequest(ModelState);
            }

            var task = await _employeeTaskService.CreateEmployeeTaskAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateEmployeeTask));
            return CreatedAtAction(nameof(GetEmployeeTaskById), new { id = task.Id }, task);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(CreateEmployeeTask));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateEmployeeTask));
            return StatusCode(500, "An error occurred while creating the employee task.");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HR")]
    public async Task<ActionResult<EmployeeTaskDto>> UpdateEmployeeTask(int id, [FromBody] UpdateEmployeeTaskDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateEmployeeTask));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateEmployeeTask");
                return BadRequest(ModelState);
            }

            var task = await _employeeTaskService.UpdateEmployeeTaskAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateEmployeeTask));
            return Ok(task);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "EmployeeTask not found in {MethodName}", nameof(UpdateEmployeeTask));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateEmployeeTask));
            return StatusCode(500, "An error occurred while updating the employee task.");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HR")]
    public async Task<ActionResult> DeleteEmployeeTask(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteEmployeeTask));

            var deleted = await _employeeTaskService.DeleteEmployeeTaskAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("EmployeeTask with id {Id} not found for deletion", id);
                return NotFound($"EmployeeTask with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteEmployeeTask));
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteEmployeeTask));
            return StatusCode(500, "An error occurred while deleting the employee task.");
        }
    }

    [HttpPost("search")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<SearchResultDto<EmployeeTaskDto>>> SearchEmployeeTasks([FromBody] EmployeeTaskSearchDto searchDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SearchEmployeeTasks));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SearchEmployeeTasks");
                return BadRequest(ModelState);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var result = await _employeeTaskService.SearchEmployeeTasksAsync(searchDto, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName}", nameof(SearchEmployeeTasks));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SearchEmployeeTasks));
            return StatusCode(500, "An error occurred while searching employee tasks.");
        }
    }

    [HttpPatch("{id}/complete")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<EmployeeTaskDto>> CompleteTask(int id, [FromBody] CompleteTaskDto? dto = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(CompleteTask), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var notes = dto?.Notes;
            var task = await _employeeTaskService.CompleteTaskAsync(id, notes, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(CompleteTask), id);
            return Ok(task);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Task not found in {MethodName}", nameof(CompleteTask));
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(CompleteTask));
            return Forbid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation in {MethodName}", nameof(CompleteTask));
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(CompleteTask), id);
            return StatusCode(500, "An error occurred while completing the task.");
        }
    }

    [HttpPatch("{id}/reopen")]
    [Authorize(Roles = "HR")]
    public async Task<ActionResult<EmployeeTaskDto>> ReopenTask(int id, [FromBody] ReopenTaskDto? dto = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(ReopenTask), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var reason = dto?.Reason;
            var task = await _employeeTaskService.ReopenTaskAsync(id, reason, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(ReopenTask), id);
            return Ok(task);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Task not found in {MethodName}", nameof(ReopenTask));
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(ReopenTask));
            return Forbid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation in {MethodName}", nameof(ReopenTask));
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(ReopenTask), id);
            return StatusCode(500, "An error occurred while reopening the task.");
        }
    }

}

