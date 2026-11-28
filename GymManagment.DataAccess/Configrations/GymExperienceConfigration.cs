using GymManagment.Busniess.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagment.DataAccess.Configrations
{
    public class FeatureConfigration : IEntityTypeConfiguration<Feature>
    {
        public void Configure(EntityTypeBuilder<Feature> builder)
        {
            builder.Property(f => f.Name).HasMaxLength(80).IsRequired();
            builder.Property(f => f.Icon).HasMaxLength(40).IsRequired();
            builder.HasIndex(f => f.Name).IsUnique();
            builder.HasQueryFilter(f => !f.IsDeleted);
        }
    }

    public class BranchFeatureConfigration : IEntityTypeConfiguration<BranchFeature>
    {
        public void Configure(EntityTypeBuilder<BranchFeature> builder)
        {
            builder.HasKey(x => new { x.BranchId, x.FeatureId });
            builder.HasOne(x => x.Branch)
                .WithMany(b => b.BranchFeatures)
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Feature)
                .WithMany(f => f.BranchFeatures)
                .HasForeignKey(x => x.FeatureId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PlanFeatureConfigration : IEntityTypeConfiguration<PlanFeature>
    {
        public void Configure(EntityTypeBuilder<PlanFeature> builder)
        {
            builder.Property(f => f.Key).HasMaxLength(60).IsRequired();
            builder.Property(f => f.Label).HasMaxLength(120).IsRequired();
            builder.Property(f => f.ValueType).HasMaxLength(20).IsRequired();
            builder.Property(f => f.Value).HasMaxLength(120).IsRequired();
            builder.HasIndex(f => new { f.PlanId, f.Key }).IsUnique();
            builder.HasOne(f => f.Plan)
                .WithMany(p => p.Features)
                .HasForeignKey(f => f.PlanId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasQueryFilter(f => !f.IsDeleted);
        }
    }

    public class GymCheckInConfigration : IEntityTypeConfiguration<GymCheckIn>
    {
        public void Configure(EntityTypeBuilder<GymCheckIn> builder)
        {
            builder.HasOne(c => c.Member)
                .WithMany()
                .HasForeignKey(c => c.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c => c.Branch)
                .WithMany()
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(c => new { c.MemberId, c.CheckInAt });
        }
    }

    public class AppNotificationConfigration : IEntityTypeConfiguration<AppNotification>
    {
        public void Configure(EntityTypeBuilder<AppNotification> builder)
        {
            builder.Property(n => n.UserId).HasMaxLength(450).IsRequired();
            builder.Property(n => n.Type).HasMaxLength(80).IsRequired();
            builder.Property(n => n.Payload).HasMaxLength(1000).IsRequired();
            builder.HasIndex(n => new { n.UserId, n.ReadAt });
        }
    }

    public class PaymentRecordConfigration : IEntityTypeConfiguration<PaymentRecord>
    {
        public void Configure(EntityTypeBuilder<PaymentRecord> builder)
        {
            builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Status).HasMaxLength(20).IsRequired();
            builder.Property(p => p.Method).HasMaxLength(30).IsRequired();
            builder.Property(p => p.ReceiptNumber).HasMaxLength(40);
            builder.Property(p => p.ProviderReference).HasMaxLength(120);
            builder.HasIndex(p => p.ProviderReference);
            builder.HasOne(p => p.Plan)
                .WithMany()
                .HasForeignKey(p => p.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Member)
                .WithMany()
                .HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
