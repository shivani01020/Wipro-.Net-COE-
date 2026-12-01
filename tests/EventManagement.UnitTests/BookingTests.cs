using EventManagement.Domain.Entities;

namespace EventManagement.UnitTests;

public class BookingTests
{
    [Fact]
    public void NewBooking_ShouldHaveConfirmedStatus()
    {
        // Arrange
        var booking = new Booking();

        // Assert
        Assert.Equal("Confirmed", booking.Status);
    }

    [Fact]
    public void NewBooking_ShouldNotBeAttended()
    {
        // Arrange
        var booking = new Booking();

        // Assert
        Assert.False(booking.IsAttended);
    }

    [Fact]
    public void NewBooking_ShouldHaveDefaultBookingDate()
    {
        // Arrange
        var before = DateTime.UtcNow;
        var booking = new Booking();
        var after = DateTime.UtcNow;

        // Assert
        Assert.InRange(booking.BookingDate, before, after);
    }
}