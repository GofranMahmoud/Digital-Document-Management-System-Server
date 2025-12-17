using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Notifications;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Enums;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController( INotificationService _notificationService ,
                                     ILogger<NotificationController> _logger): ControllerBase
{

    [HttpGet]
    [Authorize(Roles = "Employee,HR,Admin")]
    public async Task<ActionResult<List<NotificationDto>>> GetAllNotifications()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllNotifications));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var notifications = await _notificationService.GetNotificationsByRecipientUserIdAsync(int.Parse(currentUserId));

            _logger.LogInformation("End: {MethodName}", nameof(GetAllNotifications));
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllNotifications));
            return StatusCode(500, "An error occurred while retrieving notifications.");
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Employee,HR,Admin")]
    public async Task<ActionResult<NotificationDto>> GetNotificationById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationById));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var notification = await _notificationService.GetNotificationByIdAsync(id);
            if (notification == null)
            {
                _logger.LogWarning("Notification with id {Id} not found", id);
                return NotFound($"Notification with id {id} not found.");
            }

            if (notification.RecipientUserId.ToString() != currentUserId && !User.IsInRole("HR") && !User.IsInRole("Admin"))
            {
                return Forbid("You are not allowed to access this notification.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationById));
            return Ok(notification);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationById));
            return StatusCode(500, "An error occurred while retrieving the notification.");
        }
    }

    [HttpGet("recipient/{recipientUserId}")]
    [Authorize(Roles = "Employee,HR,Admin")]
    public async Task<ActionResult<List<NotificationDto>>> GetNotificationsByRecipient(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationsByRecipient));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User ID not found in token.");
            }

            if (recipientUserId.ToString() != currentUserId && !User.IsInRole("HR") && !User.IsInRole("Admin"))
            {
                return Forbid("You are not allowed to access these notifications.");
            }

            var notifications = await _notificationService.GetNotificationsByRecipientUserIdAsync(recipientUserId);

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationsByRecipient));
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationsByRecipient));
            return StatusCode(500, "An error occurred while retrieving notifications.");
        }
    }

    [HttpGet("recipient/{recipientUserId}/unread")]
    [Authorize(Roles = "Employee,HR,Admin")]
    public async Task<ActionResult<List<NotificationDto>>> GetUnreadNotificationsByRecipient(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetUnreadNotificationsByRecipient));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User ID not found in token.");
            }

            if (recipientUserId.ToString() != currentUserId && !User.IsInRole("HR") && !User.IsInRole("Admin"))
            {
                return Forbid("You are not allowed to access these notifications.");
            }

            var notifications = await _notificationService.GetUnreadNotificationsByRecipientUserIdAsync(recipientUserId);

            _logger.LogInformation("End: {MethodName}", nameof(GetUnreadNotificationsByRecipient));
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetUnreadNotificationsByRecipient));
            return StatusCode(500, "An error occurred while retrieving unread notifications.");
        }
    }

    [HttpGet("type/{type}")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<List<NotificationDto>>> GetNotificationsByType(NotificationType type)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationsByType));

            var notifications = await _notificationService.GetNotificationsByTypeAsync(type);

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationsByType));
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationsByType));
            return StatusCode(500, "An error occurred while retrieving notifications.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<NotificationDto>> CreateNotification([FromBody] CreateNotificationDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateNotification));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateNotification");
                return BadRequest(ModelState);
            }

            var notification = await _notificationService.CreateNotificationAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateNotification));
            return CreatedAtAction(nameof(GetNotificationById), new { id = notification.Id }, notification);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(CreateNotification));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateNotification));
            return StatusCode(500, "An error occurred while creating the notification.");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<NotificationDto>> UpdateNotification(int id, [FromBody] UpdateNotificationDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateNotification));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateNotification");
                return BadRequest(ModelState);
            }

            var notification = await _notificationService.UpdateNotificationAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateNotification));
            return Ok(notification);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Notification not found in {MethodName}", nameof(UpdateNotification));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateNotification));
            return StatusCode(500, "An error occurred while updating the notification.");
        }
    }

    [HttpPut("{id}/mark-read")]
    [Authorize(Roles = "Employee,HR,Admin")]
    public async Task<ActionResult> MarkAsRead(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(MarkAsRead));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var notification = await _notificationService.GetNotificationByIdAsync(id);
            if (notification == null)
            {
                return NotFound($"Notification with id {id} not found.");
            }

            if (notification.RecipientUserId.ToString() != currentUserId && !User.IsInRole("HR") && !User.IsInRole("Admin"))
            {
                return Forbid("You are not allowed to mark this notification as read.");
            }

            await _notificationService.MarkAsReadAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(MarkAsRead));
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Notification not found in {MethodName}", nameof(MarkAsRead));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(MarkAsRead));
            return StatusCode(500, "An error occurred while marking notification as read.");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteNotification(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteNotification));

            var deleted = await _notificationService.DeleteNotificationAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Notification with id {Id} not found for deletion", id);
                return NotFound($"Notification with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteNotification));
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteNotification));
            return StatusCode(500, "An error occurred while deleting the notification.");
        }
    }
}

