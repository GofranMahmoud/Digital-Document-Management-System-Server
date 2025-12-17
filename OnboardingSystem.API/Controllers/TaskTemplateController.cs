using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.TaskTemplates;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class TaskTemplateController (ITaskTemplateService _taskTemplateService ,
                                     ILogger<TaskTemplateController> _logger): ControllerBase
{
  
    [HttpGet]
    public async Task<ActionResult<List<TaskTemplateDto>>> GetAllTaskTemplates()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllTaskTemplates));

            var templates = await _taskTemplateService.GetAllTaskTemplatesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllTaskTemplates));
            return Ok(templates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllTaskTemplates));
            return StatusCode(500, "An error occurred while retrieving task templates.");
        }
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<TaskTemplateDto>>> GetActiveTaskTemplates()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveTaskTemplates));

            var templates = await _taskTemplateService.GetActiveTaskTemplatesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveTaskTemplates));
            return Ok(templates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveTaskTemplates));
            return StatusCode(500, "An error occurred while retrieving active task templates.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskTemplateDto>> GetTaskTemplateById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskTemplateById));

            var template = await _taskTemplateService.GetTaskTemplateByIdAsync(id);
            if (template == null)
            {
                _logger.LogWarning("TaskTemplate with id {Id} not found", id);
                return NotFound($"TaskTemplate with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskTemplateById));
            return Ok(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskTemplateById));
            return StatusCode(500, "An error occurred while retrieving the task template.");
        }
    }

    [HttpGet("name/{name}")]
    public async Task<ActionResult<TaskTemplateDto>> GetTaskTemplateByName(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskTemplateByName));

            var template = await _taskTemplateService.GetTaskTemplateByNameAsync(name);
            if (template == null)
            {
                _logger.LogWarning("TaskTemplate with name {Name} not found", name);
                return NotFound($"TaskTemplate with name {name} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskTemplateByName));
            return Ok(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskTemplateByName));
            return StatusCode(500, "An error occurred while retrieving the task template.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<TaskTemplateDto>> CreateTaskTemplate([FromBody] CreateTaskTemplateDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateTaskTemplate));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateTaskTemplate");
                return BadRequest(ModelState);
            }

            var template = await _taskTemplateService.CreateTaskTemplateAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateTaskTemplate));
            return CreatedAtAction(nameof(GetTaskTemplateById), new { id = template.Id }, template);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(CreateTaskTemplate));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateTaskTemplate));
            return StatusCode(500, "An error occurred while creating the task template.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TaskTemplateDto>> UpdateTaskTemplate(int id, [FromBody] UpdateTaskTemplateDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateTaskTemplate));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateTaskTemplate");
                return BadRequest(ModelState);
            }

            var template = await _taskTemplateService.UpdateTaskTemplateAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateTaskTemplate));
            return Ok(template);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "TaskTemplate not found in {MethodName}", nameof(UpdateTaskTemplate));
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(UpdateTaskTemplate));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateTaskTemplate));
            return StatusCode(500, "An error occurred while updating the task template.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTaskTemplate(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteTaskTemplate));

            var deleted = await _taskTemplateService.DeleteTaskTemplateAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("TaskTemplate with id {Id} not found for deletion", id);
                return NotFound($"TaskTemplate with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteTaskTemplate));
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteTaskTemplate));
            return StatusCode(500, "An error occurred while deleting the task template.");
        }
    }

    [HttpGet("check-name/{name}")]
    public async Task<ActionResult<bool>> CheckNameExists(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckNameExists));

            var exists = await _taskTemplateService.CheckIfNameExistsAsync(name);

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

