using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class FileRepository(DBMA dbm) : BaseRepository(dbm), IFileRepository
{
    public string AddRange(FileMetadata[] fileMetadatas)
    {
        return DBM.BulkMerge(fileMetadatas.ToDataTable(), "file_metadata");
    }

    public string GetByIds(IEnumerable<Guid> ids, out List<FileMetadata> fileMetadatas)
    {
        return DBM_RO.GetList("usp_FileMetadata_GetByIds", new { Ids = string.Join(",", ids) }, out fileMetadatas);
    }

    public string GetByLinkedEntityIds(IEnumerable<string> ids, out List<FileMetadata> fileMetadatas)
    {
        return DBM_RO.GetList(
            "usp_FileMetadata_FindByLinkedEntityIds",
            new { LinkedEntityIds = string.Join(",", ids) },
            out fileMetadatas);
    }

    public string DeleteRange(List<Guid> ids)
    {
        return DBM.ExecStore("usp_FileMetadata_DeleteByIds", new { Ids = string.Join(",", ids) });
    }

    public string DeleteByLinkedEntityId(Guid id)
    {
        return DBM.ExecStore("usp_FileMetadata_DeleteByLinkedEntityId", new { EntityId = id });
    }

    public async Task<ErrorOr<string>> AddRangeAsync(FileMetadata[] fileMetadatas)
    {
       
        var result = await dbm.BulkMergeAsync(fileMetadatas.ToDataTable(), "file_metadata");
        if (result.IsError) return result.Errors;
        return "";
    }

    public async Task<ErrorOr<string>> DeleteByLinkedEntityIdAsync(Guid id)
    {
        var result = await DBMA.ExecStoreAsync("usp_FileMetadata_DeleteByLinkedEntityId", new { EntityId = id });
        if(result.IsError) return result.Errors;
        return "";
    }
}
