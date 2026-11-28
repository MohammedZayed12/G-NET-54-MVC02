using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GymManagment.DataAccess.Configrations
{
    public class ProductConfigrationcs : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Price).HasPrecision(18,2).IsRequired();
            builder.Property(x => x.StockQuantity).IsRequired();

            builder.HasOne(c=>c.Category)
             .WithMany(p => p.Products)
             .HasForeignKey(c => c.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new {x.Name,x.CategoryId })
                .IsUnique();

            builder.ToTable("Products", t =>
            {
                t.HasCheckConstraint("CK_Product_Price", "[Price] > 0");
                t.HasCheckConstraint("CK_Product_StockQuantity", "[StockQuantity] >= 0");
            });
            

        }
    }
}

          