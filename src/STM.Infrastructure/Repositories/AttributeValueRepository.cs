using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class AttributeValueRepository() : IAttributeValueRepository
{
    private const string TableName = "attribute_value";

    public Task<ErrorOr<List<AttributeValue>>> GetAll(Guid? id, int pageNumber, int pageSize, string? searchText)
    {
        return DBMA.GetListAsync<AttributeValue>(
             "usp_AttributeValue_GetAll",
             new
             {
                 AttributeId = id,
                 Val = searchText,
                 PageNumber = pageNumber,
                 PageSize = pageSize
             }
         );
    }

    public Task<ErrorOr<int>> CountAll(Guid? id, string? searchText)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_AttributeValue_CountAll", new { AttributeId = id, Val = searchText });
    }

    public Task<ErrorOr<AttributeValue?>> GetById(Guid id)
    {
        return DBMA.GetOneAsync<AttributeValue>("usp_AttributeValue_GetById", new { Id = id });
    }

    public Task Create(AttributeValue attributeval)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Insert", attributeval);
    }

    public async Task<ErrorOr<string>> Upsert(AttributeValue attributeValue)
    {
        return await Upsert([attributeValue]);
    }

    public async Task<ErrorOr<string>> Upsert(IEnumerable<AttributeValue> attributeValues)
    {

        var result = await DBMA.BulkMergeAsync(attributeValues.ToDataTable(), TableName);
        if (result.IsError) return result.Errors;
        return "";
    }

    public Task Update(AttributeValue attributeval)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Update", attributeval);
    }

    public Task Delete(Guid id, string lastUpdatedBy)
    {
        return DBMA.ExecStoreAsync("usp_AttributeValue_Delete", new
        {
            ID = id,
            LastUpdatedBy = lastUpdatedBy
        });
    }

    public Task<ErrorOr<Success>> UpsertForUpdate(IEnumerable<AttributeValue> rows, CancellationToken ct = default)
    {
        var dt = rows.Select(x => new
        {
            Id = x.Id,
            AttributeId = x.AttributeId,
            Val = x.Val,
            IsDeleted = x.IsDeleted,
            LastUpdatedAt = x.LastUpdatedAt,
            LastUpdatedBy = x.LastUpdatedBy
        }).ToDataTable();

        return DBMA.BulkMergeAsync(dt, TableName, cancellationToken: ct);
    }
    public async Task<ErrorOr<List<LookupVm>>> GetCombobox(Guid? attributeId = null)
    {
        return await DBMA.GetListAsync<LookupVm>(
        "usp_AttributeValue_GetCombobox",
        new { AttributeId = attributeId?.ToString() }
    );
    }

}
