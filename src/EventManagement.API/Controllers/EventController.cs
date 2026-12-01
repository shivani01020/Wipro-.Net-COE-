using EventManagement.Application.Events;
using EventManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var events = await _eventService.GetAllAsync();

        return Ok(events);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var eventEntity = await _eventService.GetByIdAsync(id);

        if (eventEntity == null)
        {
            return NotFound(new { message = "Event not found." });
        }

        return Ok(eventEntity);
    }

    [HttpPost]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> Create(Event eventEntity)
    {
        var createdEvent = await _eventService.CreateAsync(eventEntity);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEvent.Id },
            createdEvent);
    }

   [HttpPut("{id}")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> Update(int id, Event eventEntity)
    {
        var updated = await _eventService.UpdateAsync(id, eventEntity);

        if (!updated)
        {
            return NotFound(new { message = "Event not found." });
        }

        return Ok(new { message = "Event updated successfully." });
    }

    [HttpDelete("{id}")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _eventService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = "Event not found." });
        }

        return Ok(new { message = "Event deleted successfully." });
    }

    [HttpPut("{id}/publish")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> Publish(int id)
{
    var published = await _eventService.PublishAsync(id);

    if (!published)
        return NotFound(new { message = "Event not found." });

    return Ok(new { message = "Event published successfully." });
}

[HttpPut("{id}/cancel")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> Cancel(int id)
{
    var result = await _eventService.CancelAsync(id);

    if (!result)
    {
        return NotFound(new
        {
            message = "Event not found."
        });
    }

    return Ok(new
    {
        message = "Event cancelled successfully."
    });
}
}