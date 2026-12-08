using Microsoft.EntityFrameworkCore;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.User;

namespace Eato.Api.DataContexts.Seeders;

public static class AuthSeeder
{
    public static async Task SeedAsync(AppDataContext context)
    {
        var statuses = new[]
        {
            new Status { StatusId = 1, StatusName = "Active" },
            new Status { StatusId = 2, StatusName = "Pending Verification" },
            new Status { StatusId = 3, StatusName = "Deleted" },
            new Status { StatusId = 4, StatusName = "Inactive" }
        };
        foreach (var status in statuses)
        {
            if (!await context.Statuses.AnyAsync(existing => existing.StatusId == status.StatusId))
            {
                context.Statuses.Add(status);
            }
        }

        var roles = new[]
        {
            new Role { RoleId = 1, RoleName = "Super Admin" },
            new Role { RoleId = 2, RoleName = "Admin" },
            new Role { RoleId = 3, RoleName = "Customer" },
            new Role { RoleId = 4, RoleName = "Premium User" },
            new Role { RoleId = 5, RoleName = "Delivery Partner" }
        };
        foreach (var role in roles)
        {
            var existing = await context.Roles.FirstOrDefaultAsync(existing => existing.RoleId == role.RoleId);
            if (existing == null)
            {
                context.Roles.Add(role);
            }
            else if (existing.RoleName != role.RoleName)
            {
                existing.RoleName = role.RoleName;
            }
        }

        await context.SaveChangesAsync();
    }
}