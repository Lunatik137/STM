namespace STM.Application.Common.Repositories;

public interface IUnitOfWork : IDisposable
{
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
    IAttributeValueRepository AttributeValues { get; }
    void Begin();
    void Commit();
    void Rollback();
}
