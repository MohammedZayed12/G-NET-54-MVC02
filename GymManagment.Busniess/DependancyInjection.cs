 using GymManagment.Busniess.Services.MemberServices;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagment.Busniess
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection service)
        {
            service.AddScoped<IMemberServices, MemberServices>();

            return service;
        }
    }
}
 