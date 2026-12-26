using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryApi.Data;

public class PostgresDesignTimeFactory : IDesignTimeDbContextFactory<PostgresAppDbContext>
{
    public PostgresAppDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__PostgresConnection")
            ?? "Host=localhost;Database=library;Username=postgres";
        var options = new DbContextOptionsBuilder<PostgresAppDbContext>()
            .UseNpgsql(connection).Options;
        return new PostgresAppDbContext(options);
    }
}
