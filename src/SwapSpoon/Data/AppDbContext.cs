using Microsoft.EntityFrameworkCore;
using SwapSpoon.Models;

namespace SwapSpoon.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Recipe> Recipes => Set<Recipe>();
}