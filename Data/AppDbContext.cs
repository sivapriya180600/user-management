using Microsoft.EntityFrameworkCore;
using UserDirectoryAPI.Models;

namespace UserDirectoryAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
}
