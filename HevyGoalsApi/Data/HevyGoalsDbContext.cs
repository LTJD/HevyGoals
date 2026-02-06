using Microsoft.EntityFrameworkCore;
using HevyGoalsApi.Models;
using MongoDB.EntityFrameworkCore.Extensions;

namespace HevyGoalsApi.Data;

public class HevyGoalsDbContext : DbContext
{
    public HevyGoalsDbContext(DbContextOptions<HevyGoalsDbContext> options) : base(options)
    {
    }

    public DbSet<Goal> Goals { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Goal>().ToCollection("goals");
        modelBuilder.Entity<User>().ToCollection("users");
        modelBuilder.Entity<UserSettings>().ToCollection("userSettings");
    }
}
