using Base.Application;
using Base.Application.Auth;
using Base.Application.Common.Validation;
using Base.Application.Usuarios.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Base.CrossCutting.IoC;

public static class ApplicationInjection
{
    public static IServiceCollection AddApplicationInjection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyReference).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
        });

        services.AddAutoMapper(typeof(ApplicationAssemblyReference).Assembly);

        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyReference).Assembly);

        services.AddSingleton<IPasswordEncryptor, AesPasswordEncryptor>();
       
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}