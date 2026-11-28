using Microsoft.EntityFrameworkCore;
using GymManagment.Busniess.Entitys;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;
using GymManagment.Busniess.Enum;
namespace GymManagment.DataAccess.SeedData
{
    public class MemberSeeder
    {
        public static async Task SeedMember(GymDbContext dbContext)
        {
            if (!await dbContext.Users.OfType<Member>().AnyAsync())
            {
                var members = new List<Member>
    {
                new Member
                {
                    Name = "Ahmed Mohamed",
                    Email = "ahmed@gmail.com",
                    Phone = "01012345678",
                    DateOfBirth = new DateOnly(2000, 5, 15),
                    gender = Gender.male,

                    Address = new Address
                    {
                        Street = "El Bahr Street",
                        City = "Kafr El Sheikh",
                        BuildingNumber = 10
                    },

                    photo = "ahmed.jpg",
                    joindate = DateTime.UtcNow,

                    healthRecord = new HealthRecord
                    {
                        Height = 175,
                        Weight = 72,
                        BloodType = BloodType.OPositive
                    }
                }
    };

                await dbContext.Users.AddRangeAsync(members);
                await dbContext.SaveChangesAsync();
            }
            
        }
    }
}
