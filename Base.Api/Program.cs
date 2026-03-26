using Base.Api.Middlewares;
using Base.Application.Auth;
using Base.CrossCutting.IoC;
using Base.CrossCutting.Observability;
using Base.CrossCutting.Shared.Profile;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});


// =============================================================
// 1) EXIBIR LOG NO CONSOLE DOKPLOY
// =============================================================

builder.Logging.ClearProviders();
builder.Logging.AddConsole();   
builder.Logging.AddDebug();

// =============================================================
// 1) CONFIGURAÇÃO DE SERVIÇOS (DI)
// =============================================================
builder.Services.AddBaseServices(builder.Configuration);

// ?? Observability (opt-in)
builder.Services.AddObservability(builder.Configuration);

builder.Services.AddControllers();

// =============================================================
// 2) AUTENTICAÇÃO JWT
// =============================================================
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Key))
        };
    });

builder.Services.AddAuthorization();

// =============================================================
// 3) SWAGGER + SUPORTE A JWT
// =============================================================
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Finanças API",
        Version = "v1"
    });

    // Habilita o botão "Authorize" no Swagger
    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Scheme = "Bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "Insira seu token JWT: Bearer {token}",

        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});


builder.Services.Configure<ProfilePicturesOptions>(builder.Configuration.GetSection("ProfilePictures"));

// =============================================================
// 4) BUILD DA APLICAÇÃO
// =============================================================
var app = builder.Build();

// =============================================================
// 5) PIPELINE DO ASP.NET CORE
// =============================================================
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();  // OBRIGATÓRIO ANTES DE Authorization
app.UseAuthorization();

app.MapControllers();

app.Run();
