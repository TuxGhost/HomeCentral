using HomeCentral.Core.Entities;
using Microsoft.EntityFrameworkCore;
namespace HomeCentral.Data;

public class HomeCentralDbContext : DbContext
{
    public HomeCentralDbContext(DbContextOptions<HomeCentralDbContext> options) : base(options) { }

    public DbSet<HomeText> HomeTexts { get; set; } = null!;
    public DbSet<Linken> Linken { get; set; } = null!;
    
}
