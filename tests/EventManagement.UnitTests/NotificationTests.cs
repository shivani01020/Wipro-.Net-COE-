using EventManagement.Domain.Entities;

namespace EventManagement.UnitTests;

public class NotificationTests
{
    [Fact]
    public void NewNotification_ShouldBeUnread()
    {
        // Arrange
        var notification = new Notification();

        // Assert
        Assert.False(notification.IsRead);
    }

    [Fact]
    public void NewNotification_ShouldHaveEmptyMessage()
    {
        // Arrange
        var notification = new Notification();

        // Assert
        Assert.Equal(string.Empty, notification.Message);
    }

    [Fact]
    public void NewNotification_ShouldHaveEmptyType()
    {
        // Arrange
        var notification = new Notification();

        // Assert
        Assert.Equal(string.Empty, notification.Type);
    }
}