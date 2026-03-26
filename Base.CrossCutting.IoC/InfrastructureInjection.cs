using Base.CrossCutting.Shared.Logging;
using Base.Domain.Interfaces.Integrity;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Interfaces.Services;
using Base.Domain.Interfaces.Storage;
using Base.Infrastructure.Email;
using Base.Infrastructure.Logging.SqlServer;
using Base.Infrastructure.Messaging.Consumers;
using Base.Infrastructure.Persistence.Read.Repositories;
using Base.Infrastructure.Persistence.Read.SqlServer.Integrity;
using Base.Infrastructure.Persistence.Read.SqlServer.Repositories;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Base.Infrastructure.Persistence.Write.EF.Repositories;
using Base.Infrastructure.Services;
using Base.Infrastructure.Storage;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Base.CrossCutting.IoC;

public static class InfrastructureInjection
{
    public static IServiceCollection AddInfrastructureInjection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("dbFinancasApi")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUsuarioWriteRepository, UsuarioWriteRepository>();
        services.AddScoped<IUsuarioReadRepository, UsuarioReadRepository>();
              
        services.AddScoped<ICategoriaWriteRepository, CategoriaWriteRepository>();
        services.AddScoped<ICategoriaReadRepository, CategoriaReadRepository>();
        services.AddScoped<ICategoriaIntegrity, CategoriaIntegrity>();

        services.AddScoped<ITransacaoWriteRepository, TransacaoWriteRepository>();
        services.AddScoped<ITransacaoReadRepository, TransacaoReadRepository>();

        services.AddScoped<IDespesaFixaWriteRepository, DespesaFixaWriteRepository>();
        services.AddScoped<IDespesaFixaReadRepository, DespesaFixaReadRepository>();

        services.AddScoped<IOrcamentoWriteRepository, OrcamentoWriteRepository>();
        services.AddScoped<IOrcamentoReadRepository, OrcamentoReadRepository>();

        services.AddScoped<IRelatorioReadRepository, RelatorioReadRepository>();
        services.AddScoped<IDashboardReadRepository, DashboardReadRepository>();

        services.AddScoped<ITechnicalErrorLogger, SqlServerTechnicalErrorLogger>();
        services.AddScoped<IUsuarioFotoStorage, LocalUsuarioFotoStorage>();
        services.AddScoped<IEmailService, FakeEmailService>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<UsuarioSenhaTemporariaDefinidaConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration.GetConnectionString("RabbitMqHost") ?? "localhost");

                // CONFIGURAÇÃO DE ERRO:
                cfg.ReceiveEndpoint("usuario-senha-temporaria-definida", e =>
                {
                    // Se der erro, tenta 3 vezes com intervalo de 5 segundos entre elas
                    e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));

                    e.ConfigureConsumer<UsuarioSenhaTemporariaDefinidaConsumer>(context);
                });
            });
        });

        services.AddScoped<IRelatorioService, RelatorioService>();        

        return services;
    }
}
