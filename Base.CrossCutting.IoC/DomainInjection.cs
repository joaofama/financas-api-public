using Base.Domain.Interfaces.Services;
using Base.Domain.Services;
using Base.Domain.Specifications.CategoriaSpecs;
using Base.Domain.Specifications.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Base.CrossCutting.IoC
{
    public static class DomainInjection
    {
        public static IServiceCollection AddDomainInjection(
            this IServiceCollection services)
        {
            services.AddScoped<IBusinessSpecification<Guid>, CategoriaPodeSerExcluidaSpec>();
            services.AddScoped<IOrcamentoDomainService, OrcamentoDomainService>();
            services.AddScoped<ICategoriaPadraoService, CategoriaPadraoService>();

            return services;
        }
    }
}

