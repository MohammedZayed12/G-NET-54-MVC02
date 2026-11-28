using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagment.DataAccess.Configrations
{
    public class CategoryConfigration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            builder.Property(c => c.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.HasIndex(c => c.Name)
                .IsUnique();

            builder.ToTable("Categories");

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}