using Microsoft.EntityFrameworkCore;

namespace StevenTechnologyApi;

public class StevenDbContext(DbContextOptions<StevenDbContext> options) : DbContext(options)
{
    public DbSet<Technology> Technologies => Set<Technology>();
}
