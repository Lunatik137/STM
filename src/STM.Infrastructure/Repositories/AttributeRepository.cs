using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class AttributeRepository() : IAttributeRepository
{
    public async Task<ErrorOr<bool>> Exists(Guid id)
    {
        var scalar = await DBMA.ExecStoreScalarAsync<int>(
            "usp_Attribute_Exists",
            new { Id = id }
        );
        if (scalar.IsError) return scalar.Errors;
        return scalar.Value == 1;
    }
}
