using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class PostgresAppDbContext(DbContextOptions<PostgresAppDbContext> options)
    : AppDbContext(options);
