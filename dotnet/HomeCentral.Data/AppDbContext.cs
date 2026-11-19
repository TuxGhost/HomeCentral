using Home_Central.Data.Seeding;
using HomeCentral.Core.Entities;
using HomeCentral.Data.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCentral.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext>options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // configurations   
        //builder.ApplyConfiguration(new AspNetUserConfiguration());        
        //builder.ApplyConfiguration(new AspNetRoleConfiguration());
        //builder.ApplyConfiguration(new AspNetRolesSeeding());
        //builder.ApplyConfiguration(new AspNetUserRoleConfiguration());
        
    }
}
