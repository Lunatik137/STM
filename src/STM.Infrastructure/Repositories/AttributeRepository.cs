using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Infrastructure.Repositories.Common;
using BSSA.Common.Data;
using ErrorOr;
using BSS;
namespace STM.Infrastructure.Repositories;

public class AttributeRepository(DBMA dbm) :
    RepositoryBase<Domain.Entities.Attribute, Guid>(dbm, "attributes"),
    IAttributeRepository
{
    public Task<ErrorOr<List<Domain.Entities.Attribute>>> GetAllAsync(int pageNumber, int pageSize, string? searchText, Guid? productCategoryId = null)
    {
        return DBMA.GetListAsync<Domain.Entities.Attribute>(
            "usp_Attribute_GetAll",
            new
            {
                _ProductCategoryId = productCategoryId?.ToString(),
                _Name = searchText,
                _PageNumber = pageNumber,
                _PageSize = pageSize
            }
        );
    }

    public Task<ErrorOr<Domain.Entities.Attribute?>> GetByIdAsync(Guid id)
    {
        return DBMA.GetOneAsync<Domain.Entities.Attribute>("usp_Attribute_GetById2", new { Id = id.ToString() });
    }

    public Task<ErrorOr<Success>> CreateAsync(Domain.Entities.Attribute attribute)
    {
        return DBMA.ExecStoreAsync("usp_Attribute_Create", new
        {
            _Id = attribute.Id.ToString(),
            _ProductCategoryId = attribute.ProductCategoryId?.ToString(),
            _Name = attribute.Name,
            _Description = attribute.Description,
            _CreatedBy = attribute.CreatedBy
        });
    }

    public Task<ErrorOr<Success>> UpdateAsync(Domain.Entities.Attribute attribute)
    {
        return DBMA.ExecStoreAsync("usp_Attribute_Update", new
        {
            _Id = attribute.Id.ToString(),
            _ProductCategoryId = attribute.ProductCategoryId?.ToString(),
            _Name = attribute.Name,
            _Description = attribute.Description,
            _LastUpdatedBy = attribute.LastUpdatedBy
        });
    }

    public Task<ErrorOr<Success>> DeleteAsync(Guid id, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_Attribute_Delete", new
        {
            _Id = id.ToString(),
            _LastUpdatedBy = lastUpdatedBy
        });
    }

    public Task<ErrorOr<int>> CountAllAsync(string? searchText, Guid? productCategoryId = null)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_Attribute_CountAll", new
        {
            _ProductCategoryId = productCategoryId?.ToString(),
            _Name = searchText
        });
    }

    public async Task<ErrorOr<List<LookupVm>>> GetComboboxAsync()
    {
        var result = await DBMA.GetListAsync<Domain.Entities.Attribute>("usp_Attribute_GetCombobox");
        if (result.IsError)
            return result.Errors;

        var lookupList = result.Value.Select(a => new LookupVm(a.Id.ToString(), a.Name)).ToList();
        return lookupList;
    }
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
