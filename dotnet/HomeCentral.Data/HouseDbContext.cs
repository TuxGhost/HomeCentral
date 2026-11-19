using HomeCentral.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCentral.Data;

public class HouseDbContext : DbContext
{
    public HouseDbContext(DbContextOptions<HouseDbContext> options) : base(options) { }
    public DbSet<WoningVerbruik> WoningVerbruik { get; set; } = null!;        
}
