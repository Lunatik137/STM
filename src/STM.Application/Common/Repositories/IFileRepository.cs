using ErrorOr;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IFileRepository
{
    string AddRange(FileMetadata[] fileMetadatas);
    string GetByIds(IEnumerable<Guid> ids, out List<FileMetadata> fileMetadatas);
    string GetByLinkedEntityIds(IEnumerable<string> ids, out List<FileMetadata> fileMetadatas);
    string DeleteRange(List<Guid> ids);
    string DeleteByLinkedEntityId(Guid id);

    Task<ErrorOr<string>> AddRangeAsync(FileMetadata[] fileMetadatas);
    Task<ErrorOr<string>> DeleteByLinkedEntityIdAsync(Guid id);
}
