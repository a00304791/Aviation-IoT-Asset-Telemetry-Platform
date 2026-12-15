using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IoTPlatform.Infrastructure.Data;

public class IoTPlatformDbContextFactory
    : IDesignTimeDbContextFactory<IoTPlatformDbContext>
{
    public IoTPlatformDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<IoTPlatformDbContext>();

        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=AviationIoTPlatform;Trusted_Connection=True;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);

        return new IoTPlatformDbContext(optionsBuilder.Options);
    }
}
