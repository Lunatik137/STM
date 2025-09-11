using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface ISystemKeyRepository
{
    string GetAllSystemKey(out List<SystemKey> list);
}