using GymManagment.DataAccess.Configrations;
using Microsoft.EntityFrameworkCore;
using GymManagment.Busniess.Entitys;
 using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace GymManagment.DataAccess.AppDpContext
{
    //ApplicationUser is the class that i created in the business layer and it inherits from (identityuserclass) that is provided by this library (Microsoft.AspNetCore.Identity.EntityFrameworkCore)
    public class AppDpContext : IdentityDbContext<ApplicationUser>
    {
        #region Properties
        // if i use identitydbcontext i will not need to add the above three lines because they are already included in identitydbcontext
        /*
                public DbSet<ApplicationUser> ApplicationUsers { get; set; }
                IdentityRole:Microsoft.AspNetCore.Identity.EntityFrameworkCore دا موجود في الغله ولكن لازم انزل المكتبه اللي اسمها  
                public DbSet<IdentityRole> Roles { get; set; }
                IdentityRole:Microsoft.AspNetCore.Identity.EntityFrameworkCore دا موجود في الغله ولكن لازم انزل المكتبه اللي اسمها  
                public DbSet<IdentityUserRole<string>> UserRoles { get; set; }
        */
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Category> Categores { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Session> sessions { get; set; }
        public DbSet<MemberShip> memberShips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<HealthRecord> healthRecords { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<LowStockAlert> LowStockAlerts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<BranchFeature> BranchFeatures { get; set; }
        public DbSet<PlanFeature> PlanFeatures { get; set; }
        public DbSet<GymCheckIn> GymCheckIns { get; set; }
        public DbSet<AppNotification> Notifications { get; set; }
        public DbSet<PaymentRecord> Payments { get; set; }
        #endregion

        #region Constructors
        public AppDpContext(DbContextOptions<AppDpContext> options)
            : base(options)
        {
        }
        #endregion

        #region Protected Methods
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymMangmentMin;Trusted_Connection=true;trustservercertificate=true ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new PlanConfigration());
            modelBuilder.ApplyConfiguration(new CategoryConfigration());
            modelBuilder.ApplyConfiguration(new UserConfigrations<User>());
            modelBuilder.ApplyConfiguration(new SessionConfigration());
            modelBuilder.ApplyConfiguration(new BoockingConfigrations());
            modelBuilder.ApplyConfiguration(new HealthRecordConfigrations());
            modelBuilder.ApplyConfiguration(new MemberShipConfigration());
            modelBuilder.ApplyConfiguration(new LowStockAlertConfigration());
            modelBuilder.ApplyConfiguration(new ProductConfigrationcs());
            modelBuilder.ApplyConfiguration(new ApplicationUserConfigration());
            modelBuilder.ApplyConfiguration(new BranchConfigration());
            modelBuilder.ApplyConfiguration(new FeatureConfigration());
            modelBuilder.ApplyConfiguration(new BranchFeatureConfigration());
            modelBuilder.ApplyConfiguration(new PlanFeatureConfigration());
            modelBuilder.ApplyConfiguration(new GymCheckInConfigration());
            modelBuilder.ApplyConfiguration(new AppNotificationConfigration());
            modelBuilder.ApplyConfiguration(new PaymentRecordConfigration());

        }
        #endregion
    }
}