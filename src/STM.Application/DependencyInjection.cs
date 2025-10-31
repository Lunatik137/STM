using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Services;
using STM.Application.Services.PaymentService;
using System.Reflection;

namespace STM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<IAttributeService, AttributeService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IFunctionService, FunctionService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<ISystemKeyService, SystemKeyService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IPositionService, PositionService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductCategoryService, ProductCategoryService>();
        services.AddScoped<IAttributeValueService, AttributeValueService>();
        services.AddScoped<IBannerService, BannerService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IShopService, ShopService>();
        services.AddScoped<IZaloPayService, ZaloPayService>();
        services.AddScoped<IVoucherService, VoucherService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IMomoService, MomoService>();
        services.AddScoped<IFlashService, FlashService>();
        services.AddScoped<IChatService, ChatService>();
        return services;
    }
}
