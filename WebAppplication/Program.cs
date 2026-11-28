using GymManagement.Hubs;
using GymManagement.Security;
using GymManagment.Busniess;
using GymManagment.Busniess.Attatchments;
using GymManagment.Busniess.Authorization;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.Services.BookingService;
using GymManagment.Busniess.Services.MemberShipServices;
using GymManagment.Busniess.Services.PlanServices;
using GymManagment.Busniess.Services.SessionServices;
using GymManagment.Busniess.Services.TrainerServices;
using GymManagment.DataAccess.Repository.Class;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using GymManagement.Services;
using System.Threading.RateLimiting;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess;


public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = global::Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
        });
        builder.Services.AddSignalR();
        builder.Services.AddScoped<IAppEmailSender, SmtpEmailSender>();
        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy("auth-email", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });
        builder.Services.AddSingleton<QrTokenService>();
        // Register DbContext so controllers can receive AppDpContext via DI
        builder.Services.AddDataAccess(builder.Configuration);
        builder.Services.AddBusinessLogic();

        builder.Services.AddScoped<IplanRepository, PlanRepository>();
        builder.Services.AddScoped<IplanService, PlanService>();
        builder.Services.AddScoped<IMemberShipRepository, MemberShipRepo>();
        builder.Services.AddScoped<ImemberShipService, MemberShipService>();
        builder.Services.AddScoped<IunitOfWork, UnitOfWork>();
        builder.Services.AddScoped<ITrainerService, TrainerService>();
        builder.Services.AddScoped<IsessionRepository, SessionRepository>();
        builder.Services.AddScoped<IsessionServices, SessionServices>();
        builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
        builder.Services.AddScoped<IAttatchmentServices, AttachmentServices>();
        builder.Services.AddScoped<IBookingRepository, BookingRepository>();
        builder.Services.AddScoped<IBookingService,BookingService>();
        builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(confg =>
        {
            confg.Password.RequireDigit = true;
            confg.Password.RequireLowercase = true;
            confg.Password.RequireUppercase = true;
            confg.Password.RequireNonAlphanumeric = true;
            confg.Password.RequiredLength = 8;
            confg.User.RequireUniqueEmail = true;
            confg.SignIn.RequireConfirmedEmail = true;
            // If the user try the maximum number of failed login attempts, the account will be locked for 5 minutes.
            confg.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            confg.Lockout.MaxFailedAccessAttempts = 5;
        }).AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();

        builder.Services.Configure<SecurityStampValidatorOptions>(options =>
        {
            options.ValidationInterval = TimeSpan.FromMinutes(5);
        });

        // Define a policy that requires users to have the permission to create plans.
        builder.Services.AddAuthorization(Options =>
        {
            // Add a rule named "plan.create" to control who can create plans.
             Options.AddPolicy("plans.create",
            // Check that the user has the permission to create plans.
            policy => policy.RequireClaim("Permission", AppPermissions.PlansCreate));

            Options.AddPolicy("plans.read",
                policy => policy.RequireClaim("Permission", AppPermissions.PlansRead));

            Options.AddPolicy("plans.update",
                policy => policy.RequireClaim("Permission", AppPermissions.PlansUpdate));

            Options.AddPolicy("plans.delete",
                policy => policy.RequireClaim("Permission", AppPermissions.PlansDelete));

            Options.AddPolicy("roles.read",
                policy => policy.RequireClaim("Permission", AppPermissions.RolesRead));

            Options.AddPolicy("roles.manage",
                policy => policy.RequireClaim("Permission", AppPermissions.RolesManage));

            Options.AddPolicy("members.read",
                 policy => policy.RequireClaim("Permission", AppPermissions.MembersRead));

            Options.AddPolicy("members.create",
                policy => policy.RequireClaim("Permission", AppPermissions.MembersCreate));

            Options.AddPolicy("members.update",
                policy => policy.RequireClaim("Permission", AppPermissions.MembersUpdate));

            Options.AddPolicy("members.delete",
                policy => policy.RequireClaim("Permission", AppPermissions.MembersDelete));

            Options.AddPolicy("attendance.scan",
                policy => policy.RequireClaim("Permission", AppPermissions.AttendanceScan));

            Options.AddPolicy("payments.read",
                policy => policy.RequireClaim("Permission", AppPermissions.PaymentsRead));

            Options.AddPolicy("payments.create",
                policy => policy.RequireClaim("Permission", AppPermissions.PaymentsCreate));

            Options.AddPolicy("branches.read",
                policy => policy.RequireClaim("Permission", AppPermissions.BranchesRead));

            Options.AddPolicy("branches.manage",
                policy => policy.RequireClaim("Permission", AppPermissions.BranchesManage));

            Options.AddPolicy("sessions.read",
                policy => policy.RequireClaim("Permission", AppPermissions.SessionsRead));

            Options.AddPolicy("sessions.manage",
                policy => policy.RequireClaim("Permission", AppPermissions.SessionsManage));

            Options.AddPolicy("courses.read",
                policy => policy.RequireClaim("Permission", AppPermissions.CoursesRead));

            Options.AddPolicy("courses.manage",
                policy => policy.RequireClaim("Permission", AppPermissions.CoursesManage));

            Options.AddPolicy(AppPermissions.ProfileRead,
                policy => policy.RequireClaim("Permission", AppPermissions.ProfileRead));

            Options.AddPolicy(AppPermissions.SubscriptionsRead,
                policy => policy.RequireClaim("Permission", AppPermissions.SubscriptionsRead));

            Options.AddPolicy(AppPermissions.QRRead,
                policy => policy.RequireClaim("Permission", AppPermissions.QRRead));

            Options.AddPolicy(AppPermissions.AttendanceRead,
                policy => policy.RequireClaim("Permission", AppPermissions.AttendanceRead));

            Options.AddPolicy(AppPermissions.MemberDashboardRead,
                policy => policy.RequireClaim("Permission", AppPermissions.MemberDashboardRead));

            Options.AddPolicy(AppPermissions.SessionsBook,
               policy => policy.RequireClaim("Permission", AppPermissions.SessionsBook));
        });

             // Configure the authentication cookie used by ASP.NET Core Identity.
        builder.Services.ConfigureApplicationCookie(options =>
        {
            // Specify the login page to redirect users to when they are not Loggedin.
                options.LoginPath = "/Account/Login";

            // Specify the access-denied page to redirect authenticated users
            // who do not have the required permissions or roles.
                 options.AccessDeniedPath = "/Account/AccessDenied";
        });
 
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext =
                scope.ServiceProvider.GetRequiredService<GymDbContext>();
            await GymManagment.DataAccess.DatabaseSeeder.DatabaseSeeder.SeedAllAsync(
                dbContext,
                scope.ServiceProvider,
                builder.Configuration,
                CancellationToken.None);
        }
        // Configure the HTTP request pipeline.
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            await next();
        });

        // 1. تفعيل دعم الملفات الثابتة (CSS, JS, Images)
        app.UseStaticFiles();

        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();    
        app.UseAuthorization();

        // 2. ضبط الـ Route بشكل طبيعي بدون WithStaticAssets
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.MapHub<NotificationHub>("/hubs/notifications");

        app.Run();
    }
}
