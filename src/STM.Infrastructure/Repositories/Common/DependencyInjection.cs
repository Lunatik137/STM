using BSS;
using BSSA.Common.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Common.Repositories;

namespace STM.Infrastructure.Repositories.Common;

internal static class DependencyInjection
{
    internal static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        DBM.ConnectionString = "[MYSQL]" + configuration.GetConnectionString("DefaultConnection");
        DBM_RO.ConnectionStringRO = "[MYSQL]" + configuration.GetConnectionString("DefaultConnection");
        DBMA.ConnectionString = "[MYSQL]" + configuration.GetConnectionString("DefaultConnection");
        services.AddScoped<DBM>();
        services.AddScoped<DBMA>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IUserDepartmentRepository, UserDepartmentRepository>();

        services.AddScoped<IAttributeRepository, AttributeRepository>();

        services.AddScoped<IOtpRepository, OtpRepository>();

        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IAttributeValueRepository, AttributeValueRepository>();
        services.AddScoped<IAttributeRepository, AttributeRepository>();

        services.AddScoped<IFileRepository, FileRepository>();
        services.AddScoped<IMailRepository, MailRepository>();

        services.AddKeyedScoped<ISystemKeyRepository, SystemKeyRepository>("original");
        services.AddScoped<ISystemKeyRepository, CachedSystemKeyRepository>();

        services.AddKeyedScoped<IFunctionRepository, FunctionRepository>("original");
        services.AddScoped<IFunctionRepository, CachedFunctionRepository>();
      
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductAttributeRepository, ProductAttributeRepository>();

        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();

        services.AddScoped<IBannerRepository, BannerRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IShopRepository, ShopRepository>();
        services.AddScoped<IProductCommentRepository, ProductCommentRepository>();
        services.AddScoped<IUserLikeRepository, UserLikeRepository>();
        services.AddScoped<IVoucherRepository, VoucherRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IFlashRepository, FlashRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        return services;
    }
}
