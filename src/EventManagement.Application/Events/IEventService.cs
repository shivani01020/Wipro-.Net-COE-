using EventManagement.Domain.Entities;

namespace EventManagement.Application.Events;

public interface IEventService
{
    Task<List<Event>> GetAllAsync();

    Task<Event?> GetByIdAsync(int id);

    Task<Event> CreateAsync(Event eventEntity);

    Task<bool> UpdateAsync(int id, Event eventEntity);

    Task<bool> DeleteAsync(int id);

    Task<bool> PublishAsync(int id);

    Task<bool> CancelAsync(int id);
}