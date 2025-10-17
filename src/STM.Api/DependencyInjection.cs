using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NSwag;
using NSwag.Generation.Processors.Security;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Templates;
using Serilog.Templates.Themes;

using STM.Api.Infrastructure.Swagger;

using STM.Api.Infrastructure;
using STM.Application.Common.Constant;
using STM.Application.Common.Interfaces;
using System.Text;


namespace STM.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();

        services.AddAuthorization();

        services.AddHttpContextAccessor();

        services.AddExceptionHandler<CustomExceptionHandler>();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
                builder
                    .WithOrigins(configuration
                        .GetSection("Cors:AllowedOrigins")
                        .GetChildren()
                        .Select(x => x.Value ?? throw new ApplicationException("Origin url cannot be empty"))
                        .ToArray())
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
        });

        services.AddOpenApi();
        services.AddOpenApiDocument(options =>
        {
            options.Title = "STM API";
            options.AddSecurity("Bearer", new OpenApiSecurityScheme
            {
                Description = "Type into the textbox: {your JWT token}.",
                Type = OpenApiSecuritySchemeType.Http,
                In = OpenApiSecurityApiKeyLocation.Header,
                Name = "Authorization",
                Scheme = "Bearer",
            });

            options.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("Bearer"));
            options.OperationProcessors.Add(new RequireSecuritySchemeProcessorAlways("Bearer"));
        });

        services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

        services.AddSerilog((serviceProvider, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(serviceProvider)
            .Enrich.FromLogContext()
            .WriteTo.Console(new ExpressionTemplate(
                "[{@t:HH:mm:ss} {@l:u3}{#if @tr is not null} ({substring(@tr,0,4)}:{substring(@sp,0,4)}){#end}] {@m}\n{@x}",
                theme: TemplateTheme.Code))
            .WriteTo.OpenTelemetry(opts =>
            {
                opts.ResourceAttributes = new Dictionary<string, object>
                {
                    ["service.name"] = "STM"
                };
            }));

        services.AddIdentityServices(configuration);

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("STM"))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .UseOtlpExporter();
        return services;
    }

    private static IServiceCollection AddIdentityServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.EndpointAccess, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.AddRequirements(new EndpointAccessRequirement());
            });

        services.AddSingleton<IAuthorizationHandler, EndpointAccessHandler>();
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, CustomAuthorizationResultHandler>();

        services.AddSingleton<IUser, CurrentUser>();
        services.AddSingleton<IToken, CurrentToken>();
        services.AddSingleton<IEndpoint, CurrentEndpoint>();

        services.AddHostedService<NotificationConsumer>();
        return services;
    }
}
