using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface ISystemKeyService
{
    string GetAll(out List<SystemKey> response);
}

public class SystemKeyService : ISystemKeyService
{
    private readonly ISystemKeyRepository _systemKeyRepository;

    public SystemKeyService(ISystemKeyRepository systemKeyRepository)
    {
        _systemKeyRepository = systemKeyRepository;
    }

    public string GetAll(out List<SystemKey> response)
    {
        return _systemKeyRepository.GetAllSystemKey(out response);
    }
}