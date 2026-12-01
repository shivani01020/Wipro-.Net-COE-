using EventManagement.Application.Events;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Events;

public class EventService : IEventService
{
    private readonly EventManagementDbContext _context;

    public EventService(EventManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _context.Events
            .OrderBy(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Event> CreateAsync(Event eventEntity)
    {
        eventEntity.Status = eventEntity.IsPublished
            ? "Published"
            : "Draft";

        _context.Events.Add(eventEntity);
        await _context.SaveChangesAsync();

        return eventEntity;
    }

    public async Task<bool> UpdateAsync(int id, Event eventEntity)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existingEvent == null)
        {
            return false;
        }

        existingEvent.Title = eventEntity.Title;
        existingEvent.Description = eventEntity.Description;
        existingEvent.Category = eventEntity.Category;
        existingEvent.Location = eventEntity.Location;
        existingEvent.StartDate = eventEntity.StartDate;
        existingEvent.EndDate = eventEntity.EndDate;
        existingEvent.Capacity = eventEntity.Capacity;
        existingEvent.IsPublished = eventEntity.IsPublished;

        existingEvent.Status = eventEntity.IsPublished
            ? "Published"
            : "Draft";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existingEvent == null)
        {
            return false;
        }

        _context.Events.Remove(existingEvent);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> PublishAsync(int id)
    {
        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (eventEntity == null)
        {
            return false;
        }

        eventEntity.IsPublished = true;
        eventEntity.Status = "Published";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CancelAsync(int id)
{
    var eventEntity = await _context.Events
        .FirstOrDefaultAsync(e => e.Id == id);

    if (eventEntity == null)
    {
        return false;
    }

    eventEntity.Status = "Cancelled";
    eventEntity.IsPublished = false;

    await _context.SaveChangesAsync();

    return true;
}
}