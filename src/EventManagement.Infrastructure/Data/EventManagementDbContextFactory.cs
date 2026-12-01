using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EventManagement.Infrastructure.Data;

public class EventManagementDbContextFactory : IDesignTimeDbContextFactory<EventManagementDbContext>
{
    public EventManagementDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EventManagementDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost\\SQLEXPRESS;Database=EventManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
        );

        return new EventManagementDbContext(optionsBuilder.Options);
    }
}