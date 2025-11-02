using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;

namespace Users.Infrastructure;

public class AppUserDbContext : DbContext
{
    public AppUserDbContext(DbContextOptions<AppUserDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
}
