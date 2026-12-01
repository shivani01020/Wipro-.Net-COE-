namespace EventManagement.Domain.Entities;

public class Booking
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int UserId { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Confirmed";

    public bool IsAttended { get; set; } = false;

    public Event? Event { get; set; }

    public User? User { get; set; }
}