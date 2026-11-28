using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
 

namespace GymManagment.DataAccess.Configrations
{
    public class TrainerConfigration : UserConfigrations<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            //Convert Enum Into String in DataBase
            builder.Property(p => p.speciality)
               .HasConversion<string>()
               .HasMaxLength(20);
                
        }
    }
}
