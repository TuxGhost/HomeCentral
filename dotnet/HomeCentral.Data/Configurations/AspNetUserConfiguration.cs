using HomeCentral.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Home_Central.Data.Seeding;

public class AspNetUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.HasData(
                new AppUser
                {
                    UserName = "root@localhost",
                    Id = "fc6b6de0-abd9-493c-9fc0-cf728261ab09",
                    NormalizedUserName = "ROOT@LOCALHOST",
                    Email = "root@localhost",
                    NormalizedEmail = "ROOT@LOCALHOST",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAEAACcQAAAAECGCcqKC8uTLYFmkqXuCTiHuuvy+7qi1AVr7/dP+GsNXcUTYbfRXeGJKQ4fEcqtszQ==", // paswoord Administrator123!
                    //SecurityStamp = "7c1d3f0a-5e2b-4b8e-9a64-2f0e8d1c3b11",
                    //ConcurrencyStamp = "b3a9e5d2-6c47-4f1a-8d0e-9c2a7f4e6b55"
                }
            ); 
    }
    
}
