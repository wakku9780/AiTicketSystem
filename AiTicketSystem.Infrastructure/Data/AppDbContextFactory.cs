using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AiTicketSystem.Infrastructure.Data;

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(
        string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=DESKTOP-8IDJ6GC\\SQLEXPRESS;Database=AiTicketSystemDb;Trusted_Connection=True;TrustServerCertificate=True");

        return new AppDbContext(
            optionsBuilder.Options);
    }
}