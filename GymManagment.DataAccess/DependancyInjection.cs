using GymManagment.DataAccess.Repository.Class;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagment.DataAccess
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection service, IConfiguration confg)
        {

            service.AddDbContext<GymDbContext>(options =>
      options.UseSqlServer(confg.GetConnectionString("DefaultConnection")));

            service.AddScoped(typeof(IRepository<>), typeof(Repository<>));


            return service;
        }
    }
}
