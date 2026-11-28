using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.SeedData
{
    public static class GymCatalogSeeder
    {
        public static async Task SeedAsync(GymDbContext db)
        {
            if (!await db.Branches.AnyAsync())
            {
                db.Branches.AddRange(
                    Branch("Nasr City", "NSR", "12 Abbas El Akkad, Nasr City, Cairo", "+20 100 220 4411",
                        "Mon–Fri  6:00 AM – 11:00 PM\nSat–Sun  8:00 AM – 10:00 PM",
                        "https://maps.google.com/?q=Nasr+City+Cairo", "/images/branch-nasr.jpg"),
                    Branch("Maadi", "MAD", "9 Road 9, Maadi, Cairo", "+20 100 220 4422",
                        "Mon–Fri  7:00 AM – 11:00 PM\nSat–Sun  8:00 AM – 9:00 PM",
                        "https://maps.google.com/?q=Maadi+Cairo", "/images/branch-maadi.jpg"),
                    Branch("Sheikh Zayed", "ZYD", "Beverly Hills, Sheikh Zayed, Giza", "+20 100 220 4433",
                        "Daily  6:00 AM – 12:00 AM",
                        "https://maps.google.com/?q=Sheikh+Zayed", "/images/branch-zayed.jpg"));
                await db.SaveChangesAsync();
            }

            if (!await db.Features.AnyAsync())
            {
                db.Features.AddRange(
                    Feature("Free parking", "bi-p-square"),
                    Feature("Sauna", "bi-droplet"),
                    Feature("Indoor pool", "bi-water"),
                    Feature("Ladies hours", "bi-person-heart"),
                    Feature("CrossFit rig", "bi-lightning"),
                    Feature("Smoothie bar", "bi-cup-straw"));
                await db.SaveChangesAsync();
            }

            if (!await db.BranchFeatures.AnyAsync())
            {
                var branches = await db.Branches.ToListAsync();
                var features = await db.Features.ToDictionaryAsync(f => f.Name);
                void Link(string code, params string[] names)
                {
                    var branch = branches.FirstOrDefault(b => b.Code == code);
                    if (branch is null) return;
                    foreach (var name in names)
                    {
                        if (features.TryGetValue(name, out var feature))
                            db.BranchFeatures.Add(new BranchFeature { BranchId = branch.Id, FeatureId = feature.Id });
                    }
                }

                Link("NSR", "Free parking", "Sauna", "CrossFit rig", "Smoothie bar");
                Link("MAD", "Free parking", "Ladies hours", "Smoothie bar");
                Link("ZYD", "Free parking", "Sauna", "Indoor pool", "CrossFit rig", "Smoothie bar");
                await db.SaveChangesAsync();
            }

            if (!await db.PlanFeatures.AnyAsync())
            {
                var plans = await db.Plans.ToListAsync();
                foreach (var plan in plans)
                {
                    var features = plan.Name.Contains("VIP", StringComparison.OrdinalIgnoreCase)
                        ? Vip()
                        : plan.Name.Contains("Premium", StringComparison.OrdinalIgnoreCase)
                            ? Premium()
                            : Basic();

                    foreach (var feature in features)
                    {
                        feature.PlanId = plan.Id;
                        feature.CreatedAt = DateTime.UtcNow;
                        db.PlanFeatures.Add(feature);
                    }
                }
                await db.SaveChangesAsync();
            }
        }

        private static Branch Branch(string name, string code, string address, string phone, string hours, string map, string image) =>
            new()
            {
                Name = name,
                Code = code,
                Address = address,
                Phone = phone,
                WorkingHours = hours,
                MapUrl = map,
                ImageUrl = image,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

        private static Feature Feature(string name, string icon) =>
            new() { Name = name, Icon = icon, CreatedAt = DateTime.UtcNow };

        private static List<PlanFeature> Basic() => new()
        {
            Item("gym_access", "Gym floor access", "boolean", "true"),
            Item("guest_passes", "Guest passes", "number", "0"),
            Item("freeze_days", "Freeze days", "number", "0")
        };

        private static List<PlanFeature> Premium() => new()
        {
            Item("gym_access", "Gym floor access", "boolean", "true"),
            Item("guest_passes", "Guest passes", "number", "2"),
            Item("group_classes", "Group classes", "boolean", "true"),
            Item("freeze_days", "Freeze days", "number", "7")
        };

        private static List<PlanFeature> Vip() => new()
        {
            Item("gym_access", "All branches", "boolean", "true"),
            Item("guest_passes", "Guest passes", "number", "4"),
            Item("personal_training_sessions", "Personal training sessions", "number", "2"),
            Item("sauna_access", "Sauna access", "boolean", "true"),
            Item("freeze_days", "Freeze days", "number", "14")
        };

        private static PlanFeature Item(string key, string label, string type, string value) =>
            new() { Key = key, Label = label, ValueType = type, Value = value };
    }
}
