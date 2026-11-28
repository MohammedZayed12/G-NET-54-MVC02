using GymManagment.Busniess.Entitys;
using GymManagment.DataAccess.SeedData;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
 using Microsoft.Extensions.DependencyInjection;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.DatabaseSeeder
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAllAsync(
            GymDbContext dbContext,
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            CancellationToken ct)
        {
            // try
            // {
            //     var plans = LoadFileJson<Plan>(SeedFolder, "Plans.json", ct);
            //     if (plans.Any())
            //     {
            //         dbContext.AddRange(plans);
            //     }
            //     await dbContext.SaveChangesAsync(ct);
            //     logger.LogInformation("DataBase Seeded");
            // }
            // catch(Exception ex)
            //{
            //     logger.LogError($"Failed DataBase Seeding{ex.Message}")
            //     throw;
            //}
            var userManager =
                    serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await PlanSeeder.SeedPlansAsync(dbContext);
            await GymCatalogSeeder.SeedAsync(dbContext);
            await CategorySeeder.SeedCategoriesAsync(dbContext);
            await MemberSeeder.SeedMember(dbContext);
            var identityResult = await IdentityDataSeeder.SeedIdentityDataAsync(
                userManager,
                roleManager,
                configuration,
                ct);

            if (!identityResult.Success)
            {
                Console.WriteLine(identityResult.Error);
            }
        }
        #region Helper Method To Seed Data By Json
        //private static List<T> LoadFileJson<T>(string seedfolder,string FileName,CancellationToken ct) 
        //{
        //    var FilePath = Path.Combine(seedfolder, "File.json");
        //    if (!File.Exists(FilePath)) throw new FileNotFoundException($"Seed Data File Is Not Found:{FilePath}");
        //    var data = File.ReadAllText(FilePath);
        //    var Option = new JsonSerializerOptions()
        //    {
        //        PropertyNameCaseInsensitive = true
        //    };
        //    var entity = JsonSerializer.Deserialize<List<T>>(data, Option);
        //    return entity;
        //}
        #endregion
    }
}
