 using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DataAccess.Configrations
{
    public class LowStockAlertConfigration : IEntityTypeConfiguration<LowStockAlert>
    {
        public void Configure(EntityTypeBuilder<LowStockAlert> builder)
        {
           builder.Property(x => x.Id).IsRequired();
                 builder.Property(x => x.StockAtDetection).IsRequired();
                 builder.Property(x => x.CreatedAtUtc).IsRequired();
                 builder.Property(x => x.ResolvedAtUtc).IsRequired(false);

            builder.HasOne(x=>x.Product)
                .WithMany(x => x.LowStockAlerts)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ProductId)
                .IsUnique()
                .HasFilter("[ResolvedAtUtc] IS NULL");
        }
    }
}
