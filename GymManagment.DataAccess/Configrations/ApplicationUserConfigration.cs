using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagment.DataAccess.Configrations
{
    public class ApplicationUserConfigration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(p => p.FirstName).HasMaxLength(50).HasColumnType("nvarchar");
            builder.Property(p => p.LastName).HasMaxLength(50).HasColumnType("nvarchar");

            builder.HasOne<Member>()
                .WithOne(m => m.ApplicationUser)
                .HasForeignKey<Member>(m => m.ApplicationUserId)
                // If the ApplicationUser is deleted, set ApplicationUserId to NULL
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne<Trainer>()
                .WithOne(t => t.ApplicationUser)
                .HasForeignKey<Trainer>(t => t.TrainerApplicationUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.Branch)
                 .WithMany()
                 .HasForeignKey(u => u.BranchId)
                 .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
