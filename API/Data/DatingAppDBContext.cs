using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class DatingAppDBContext: DbContext
{
    public DatingAppDBContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                UserName = "June"
            },
            new AppUser
            {
                Id = 2,
                UserName = "Juley"
            },
            new AppUser
            {
                Id = 3,
                UserName = "Autumn"
            }

        );
    }
}

