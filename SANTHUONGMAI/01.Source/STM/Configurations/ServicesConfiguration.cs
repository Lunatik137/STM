using STM.Service;
using STM.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace STM.Configurations
{
    public static class ServicesConfiguration
    {
        public static void ConfigureServices(this IServiceCollection services)
        {
            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IAuthenticate, AuthenticateService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IRegionService, RegionService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<ICheckRegister, CheckRegisterService>();
            services.AddScoped<IActivityLogService, ActivityLogService>();
            services.AddControllersWithViews();
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddSingleton<ITemplateSingleTonService, TemplateService>();
            services.AddHostedService<InsertLogData>();
            services.AddHostedService<RefreshSystemKey>();

        }
    }
}
