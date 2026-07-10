using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
    {
        builder.HasData(
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("3BA43D62-5360-4A30-A29A-D3F2BB371CC1"),
                ConcurrencyStamp = "4ebeedfc-8a96-4459-80aa-94e7c2b1fa22",
                Name = RoleNames.User,
                NormalizedName = RoleNames.User.ToUpper()
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("0114C45B-EB0A-4D57-950C-B435F395087F"),
                ConcurrencyStamp = "24e38ef9-0968-4fed-bc6f-8e6b2f41420b",
                Name = RoleNames.Administrator,
                NormalizedName = RoleNames.Administrator.ToUpper()
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("5B1F8C9E-9B3A-4C2D-9F7E-1A2B3C4D5E6F"),
                ConcurrencyStamp = "d1e2f3a4-b5c6-7d8e-9f0a-1b2c3d4e5f6a",
                Name = RoleNames.Organizer,
                NormalizedName = RoleNames.Organizer.ToUpper()
            }
            );
    }
}