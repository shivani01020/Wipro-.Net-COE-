
using EventManagement.Domain.Entities;

namespace EventManagement.UnitTests;

public class EventTests
{
    [Fact]
    public void NewEvent_ShouldHaveDraftStatus()
    {
        // Arrange
        var eventEntity = new Event();

        // Act
        var status = eventEntity.Status;

        // Assert
        Assert.Equal("Draft", status);
    }

    [Fact]
public void NewEvent_ShouldNotBePublished()
{
    // Arrange
    var eventEntity = new Event();

    // Assert
    Assert.False(eventEntity.IsPublished);
}

[Fact]
public void NewEvent_ShouldHaveEmptyTitle()
{
    // Arrange
    var eventEntity = new Event();

    // Assert
    Assert.Equal(string.Empty, eventEntity.Title);
}
}
