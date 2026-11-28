using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagment.DataAccess.Configrations
{

        public class BranchConfigration : IEntityTypeConfiguration<Branch>
        {
            public void Configure(EntityTypeBuilder<Branch> builder)
            {
                builder.Property(b => b.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(b => b.Code)
                    .IsRequired()
                    .HasMaxLength(20);

                builder.Property(b => b.Address).HasMaxLength(250).HasDefaultValue(string.Empty);
                builder.Property(b => b.Phone).HasMaxLength(30).HasDefaultValue(string.Empty);
                builder.Property(b => b.WorkingHours).HasMaxLength(400).HasDefaultValue(string.Empty);
                builder.Property(b => b.MapUrl).HasMaxLength(500);
                builder.Property(b => b.ImageUrl).HasMaxLength(300);

                builder.Property(b => b.IsActive)
                    .HasDefaultValue(true);

                builder.HasIndex(b => b.Code)
                    .IsUnique();
            }
        }
 }
