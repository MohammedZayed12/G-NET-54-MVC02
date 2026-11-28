using GymManagment.Busniess.Authorization;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.ResultPattern;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Security.Claims;


namespace GymManagment.DataAccess.SeedData
{
    public class IdentityDataSeeder
    {
        public async static Task<ResultPattern> SeedIdentityDataAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            CancellationToken ct)
        {
            try
            //users&roles:is found in liberary Microsoft.AspNetCore.Identity.EntityFrameworkCore
            {
                var roles = new List<IdentityRole>
                {
                    new IdentityRole("Receptionist"),
                    new IdentityRole("Trainer"),
                    new IdentityRole("Admin"),
                    new IdentityRole("Member"),
                    new IdentityRole("PlanViewer")
                };

                foreach (var roleName in roles)
                {
                    if (!await roleManager.RoleExistsAsync(roleName.Name))
                    {
                        var result = await roleManager.CreateAsync(
                            new IdentityRole(roleName.Name));

                        if (!result.Succeeded)
                        {
                            return ResultPattern.Fail(
                                $"Failed to create role: {roleName.Name}");
                        }
                    }
                }
                 var adminRole = await roleManager.FindByNameAsync("Admin");
                if (adminRole is not null)
                {
                    // دا بيجيب كل الصلاحيات بدل مكتبهم كلهم واحد واحد
                    var allPermissions = typeof(AppPermissions)
                        .GetFields(BindingFlags.Public | BindingFlags.Static)
                        .Where(f => f.IsLiteral && !f.IsInitOnly)
                        .Select(f => (string)f.GetRawConstantValue()!)
                        .ToList();

                    var claims = await roleManager.GetClaimsAsync(adminRole);

                    foreach (var permission in allPermissions)
                    {
                        if (!claims.Any(c =>
                            c.Type == "Permission" &&
                            c.Value == permission))
                        {
                            await roleManager.AddClaimAsync(
                                adminRole,
                                new Claim("Permission", permission));
                        }
                    }
                }

                var receptionistRole = await roleManager.FindByNameAsync("Receptionist");
                if (receptionistRole is not null)
                {
                     var receptionistPermissions = new List<string>
                    {
                        AppPermissions.AttendanceScan,
                        AppPermissions.MembersRead,
                        AppPermissions.MembersCreate,
                        AppPermissions.PaymentsCreate,
                        AppPermissions.PaymentsRead
                    };
 

                    var receptionistClaims = await roleManager.GetClaimsAsync(receptionistRole);
                    foreach (var permission in receptionistPermissions) 
                    {
                        if (!receptionistClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                        {
                            var result = await roleManager.AddClaimAsync(receptionistRole, new Claim("Permission", permission));
                            if (!result.Succeeded)
                            {
                                return ResultPattern.Fail($"Failed to add permission {permission} to Receptionist.");
                            }
                        }

                    }
                }

                var trainerRole = await roleManager.FindByNameAsync("Trainer");
                if(trainerRole is not null)
                {
                    var trainerPermissions = new List<string> 
                    {
                        AppPermissions.SessionsRead,
                        AppPermissions.CoursesRead 
                    };
                    //Get all claims that are assosiated to trainer like (Permission = sessions.read)
                    var trainerClaims = await roleManager.GetClaimsAsync(trainerRole);

                    var manageClaims = trainerClaims.Where(c =>
                                      c.Type == "Permission" &&
                                      c.Value == AppPermissions.SessionsManage).ToList();

                    foreach (var claim in manageClaims)
                    {
                        var removeResult = await roleManager.RemoveClaimAsync(
                            trainerRole,
                            claim);

                        if (!removeResult.Succeeded)
                        {
                            return ResultPattern.Fail(
                                $"Failed to remove sessions.manage from Trainer: " +
                                string.Join("; ",
                                    removeResult.Errors.Select(e => e.Description)));
                        }
                    }
                }
                // Add the SessionsBook permission to the existing Member role.
                var memberRole = await roleManager.FindByNameAsync("Member");

                     if (memberRole is null)
                     {
                         return ResultPattern.Fail("Member role was not found.");
                     }

                var memberClaims = await roleManager.GetClaimsAsync(memberRole);
                if (!memberClaims.Any(c =>  c.Type == "Permission" &&
                          c.Value == AppPermissions.SessionsRead))
                {
                    var result = await roleManager.AddClaimAsync(
                        memberRole,
                        new Claim("Permission", AppPermissions.SessionsRead));

                    if (!result.Succeeded)
                    {
                        return ResultPattern.Fail(
                            string.Join("; ",
                                result.Errors.Select(e => e.Description)));
                    }
                }

                var memberPermissions = new[]
                {
                    AppPermissions.SessionsBook,
                    AppPermissions.ProfileRead,
                    AppPermissions.SubscriptionsRead,
                    AppPermissions.QRRead,
                    AppPermissions.AttendanceRead,
                    AppPermissions.MemberDashboardRead,
                    AppPermissions.PlansRead
                };

                foreach (var permission in memberPermissions)
                {
                    if (memberClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                        continue;

                    var addClaimResult = await roleManager.AddClaimAsync(
                        memberRole,
                        new Claim("Permission", permission));

                    if (!addClaimResult.Succeeded)
                    {
                        return ResultPattern.Fail(
                            string.Join("; ",
                                addClaimResult.Errors.Select(e => e.Description)));
                    }
                }


                var viewerRole = await roleManager.FindByNameAsync("PlanViewer");
                if(viewerRole is not null)
                {
                    var viewercliams = await roleManager.GetClaimsAsync(viewerRole);
                    if(!viewercliams.Any(v=>v.Type== "Permission" && v.Value == AppPermissions.PlansRead))
                    {
                        await roleManager.AddClaimAsync(viewerRole, new Claim("Permission", AppPermissions.PlansRead));
                    }

                }
 

                await DisableLegacySeedAccountAsync(
                    userManager,
                    "yassen.zayed365@gmail.com",
                    "Admin");
                await DisableLegacySeedAccountAsync(
                    userManager,
                    "planviewer@test.com",
                    "PlanViewer");

                var bootstrapEmail = configuration["AdminBootstrap:Email"]?.Trim();
                var bootstrapPassword = configuration["AdminBootstrap:Password"];
                if (string.IsNullOrWhiteSpace(bootstrapEmail) != string.IsNullOrWhiteSpace(bootstrapPassword))
                {
                    return ResultPattern.Fail(
                        "Configure both AdminBootstrap:Email and AdminBootstrap:Password, or leave both unset.");
                }

                if (!string.IsNullOrWhiteSpace(bootstrapEmail) && !string.IsNullOrWhiteSpace(bootstrapPassword))
                {
                    if (string.Equals(bootstrapEmail, "yassen.zayed365@gmail.com", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(bootstrapEmail, "planviewer@test.com", StringComparison.OrdinalIgnoreCase))
                    {
                        return ResultPattern.Fail("Use a new administrator email for the secure bootstrap account.");
                    }

                    var admin = await userManager.FindByEmailAsync(bootstrapEmail);
                    if (admin is null)
                    {
                        admin = new ApplicationUser
                        {
                            FirstName = "Gym",
                            LastName = "Administrator",
                            UserName = bootstrapEmail,
                            Email = bootstrapEmail,
                            EmailConfirmed = true
                        };

                        var createAdminResult = await userManager.CreateAsync(admin, bootstrapPassword);
                        if (!createAdminResult.Succeeded)
                        {
                            return ResultPattern.Fail(string.Join("; ", createAdminResult.Errors.Select(e => e.Description)));
                        }
                    }
                    else if (!await userManager.CheckPasswordAsync(admin, bootstrapPassword))
                    {
                        return ResultPattern.Fail(
                            "AdminBootstrap:Email already exists, but its password does not match AdminBootstrap:Password.");
                    }
                    else if (!admin.EmailConfirmed)
                    {
                        admin.EmailConfirmed = true;
                        var confirmAdminResult = await userManager.UpdateAsync(admin);
                        if (!confirmAdminResult.Succeeded)
                        {
                            return ResultPattern.Fail("Could not confirm the configured bootstrap administrator account.");
                        }
                    }

                    if (!await userManager.IsInRoleAsync(admin, "Admin"))
                    {
                        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
                        if (!roleResult.Succeeded)
                        {
                            return ResultPattern.Fail(string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                        }
                    }
                }
                return ResultPattern.OK();
            }
            catch (Exception ex)
            {
                return ResultPattern.Fail($"An error occurred while seeding identity data: {ex.Message}");
            }
        }

        private static async Task DisableLegacySeedAccountAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string roleName)
        {
            var account = await userManager.FindByEmailAsync(email);
            if (account is null)
                return;

            if (await userManager.IsInRoleAsync(account, roleName))
            {
                var removeRoleResult = await userManager.RemoveFromRoleAsync(account, roleName);
                if (!removeRoleResult.Succeeded)
                    throw new InvalidOperationException("Could not revoke a legacy seeded role.");
            }

            account.LockoutEnabled = true;
            account.LockoutEnd = DateTimeOffset.MaxValue;
            var updateResult = await userManager.UpdateAsync(account);
            if (!updateResult.Succeeded)
                throw new InvalidOperationException("Could not disable a legacy seeded account.");

            var stampResult = await userManager.UpdateSecurityStampAsync(account);
            if (!stampResult.Succeeded)
                throw new InvalidOperationException("Could not invalidate a legacy seeded account session.");
        }
    }
}
