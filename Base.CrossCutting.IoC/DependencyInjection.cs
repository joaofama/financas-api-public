using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace Base.CrossCutting.IoC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBaseServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddApplicationInjection(configuration);
            services.AddDomainInjection();
            services.AddInfrastructureInjection(configuration);

            return services;
        }
    }
}


