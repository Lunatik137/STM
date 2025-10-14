namespace STM.Application.Common.Repositories;

public interface IUnitOfWork : IDisposable
{
    IAttributeRepository Attributes { get; }
    IDepartmentRepository Departments { get; }
    IFileRepository Files { get; }
    IFunctionRepository Functions { get; }
    IRoleRepository Roles { get; }
    ISystemKeyRepository SystemKeys { get; }
    IUserDepartmentRepository UserDepartments { get; }
    IUserRepository Users { get; }
    IUserRoleRepository UserRoles { get; }
    IMailRepository Mails { get; }
    IOtpRepository Otps { get; }
    IPositionRepository Positions { get; }
    IProductRepository Products { get; }
    IProductAttributeRepository ProductAttributes { get; }
    IAttributeValueRepository AttributeValues { get; }


    IProductCommentRepository ProductComments { get; }
    IUserLikeRepository UserLike { get; }

    IProductCategoryRepository ProductCategories { get; }
    IShopRepository Shops { get; }

    Task Begin();
    Task Commit();
    Task Rollback();
}
