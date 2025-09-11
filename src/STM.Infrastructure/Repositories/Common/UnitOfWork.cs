using BSS;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Common.Repositories;

namespace STM.Infrastructure.Repositories.Common;

public class UnitOfWork(DBM dbm, IServiceProvider provider) : IUnitOfWork
{
    private IUserRepository? _users;
    private ISystemKeyRepository? _systemKeys;
    private IUserDepartmentRepository? _userDepartments;
    private IDepartmentRepository? _departments;
    private IFileRepository? _files;
    private IFunctionRepository? _functions;
    private IRoleRepository? _roles;
    private IUserRoleRepository? _userRoles;
    private IMailRepository? _mails;
    private IOtpRepository? _otps;
    private IPositionRepository? _positions;
    private IProductAttributeRepository? _productAttributes;
    private IProductCategoryRepository? _productCategories;
    private IProductRepository? _products;
    private IAttributeRepository? _attributes;
    private IAttributeValueRepository? _attributeValues;

    public IRoleRepository Roles => _roles ??= provider.GetRequiredService<IRoleRepository>();
    public IUserRepository Users => _users ??= provider.GetRequiredService<IUserRepository>();
    public ISystemKeyRepository SystemKeys => _systemKeys ??= provider.GetRequiredService<ISystemKeyRepository>();
    public IUserDepartmentRepository UserDepartments => _userDepartments ??= provider.GetRequiredService<IUserDepartmentRepository>();
    public IDepartmentRepository Departments => _departments ??= provider.GetRequiredService<IDepartmentRepository>();
    public IFileRepository Files => _files ??= provider.GetRequiredService<IFileRepository>();
    public IFunctionRepository Functions => _functions ??= provider.GetRequiredService<IFunctionRepository>();
    public IUserRoleRepository UserRoles => _userRoles ??= provider.GetRequiredService<IUserRoleRepository>();
    public IMailRepository Mails => _mails ??= provider.GetRequiredService<IMailRepository>();
    public IOtpRepository Otps => _otps ??= provider.GetRequiredService<IOtpRepository>();
    public IPositionRepository Positions => _positions ??= provider.GetRequiredService<IPositionRepository>();
    public IProductAttributeRepository ProductAttributes
        => _productAttributes ??= provider.GetRequiredService<IProductAttributeRepository>();
    public IProductCategoryRepository ProductCategories
        => _productCategories ??= provider.GetRequiredService<IProductCategoryRepository>();
    public IProductRepository Products
        => _products ??= provider.GetRequiredService<IProductRepository>();
    public IAttributeRepository Attributes
        => _attributes ??= provider.GetRequiredService<IAttributeRepository>();
    public IAttributeValueRepository AttributeValues
        => _attributeValues ??= provider.GetRequiredService<IAttributeValueRepository>();

    public void Begin() => dbm.BeginTransac();

    public void Commit() => dbm.CommitTransac();

    public void Rollback() => dbm.RollBackTransac();

    public void Dispose() => dbm.Dispose();
}
