using ErrorOr;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Infrastructure.Files;

public class FileManager : IFileManager
{
    private readonly ISeaweedClient _seaweedClient;
    private readonly IFileRepository _fileRepository;

    public FileManager(ISeaweedClient seaweedClient, IFileRepository fileRepository)
    {
        _seaweedClient = seaweedClient;
        _fileRepository = fileRepository;
    }

    public async Task<string> UploadFileAsync(
        Stream stream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var assign =
            await _seaweedClient.AssignAsync(count: 1, collection: "STM", cancellationToken: cancellationToken);

        await _seaweedClient.UploadAsync(
            stream,
            fileName: $"{Guid.CreateVersion7()}{Path.GetExtension(fileName)}",
            uploadUrl: $"{assign.Url}/{assign.Fid}",
            cancellationToken);

        var fileMetadataList = new FileMetadata[1];
        fileMetadataList[0] = new FileMetadata
        {
            LinkedEntityId = Guid.CreateVersion7(),
            OriginalFileName = fileName,
            StoredFileName = null,
            MimeType = null,
            Url = $"{assign.PublicUrl}/{assign.Fid}",
            FileSize = 0
        };

        var msg = _fileRepository.AddRange(fileMetadataList);
        if (msg.Length > 0) throw new Exception(msg);

        return $"{assign.PublicUrl}/{assign.Fid}";
    }

    public async Task<IEnumerable<FileMetadata>> UploadMultipleFilesAsync(
        Guid entityId,
        (Stream Stream, string FileName, string ContentType, long Length)[] files,
        CancellationToken cancellationToken = default)
    {
        var assign = await _seaweedClient.AssignAsync(count: files.Length, collection: "STM",
            cancellationToken: cancellationToken);

        var fileMetadataList = new FileMetadata[files.Length];
        var uploadTasks = new Task<UploadResponse>[files.Length];

        for (var i = 0; i < files.Length; i++)
        {
            var fId = i == 0 ? assign.Fid : $"{assign.Fid}_{i}";
            var extension = Path.GetExtension(files[i].FileName);

            fileMetadataList[i] = new FileMetadata
            {
                LinkedEntityId = entityId,
                OriginalFileName = files[i].FileName,
                StoredFileName = $"{Guid.CreateVersion7()}{extension}",
                MimeType = files[i].ContentType,
                Url = $"{assign.PublicUrl}/{fId}",
                FileSize = files[i].Length
            };

            uploadTasks[i] = _seaweedClient.UploadAsync(
                files[i].Stream,
                fileName: fileMetadataList[i].StoredFileName,
                uploadUrl: $"{assign.Url}/{fId}",
                cancellationToken);
        }

        await Task.WhenAll(uploadTasks);
        var msg = _fileRepository.AddRange(fileMetadataList);
        if (msg.Length > 0) throw new Exception(msg);

        return fileMetadataList;
    }

    public Dictionary<Guid, FileMetadata[]> FindFiles(string[] entityIds)
    {
        var msg = _fileRepository.GetByLinkedEntityIds(entityIds, out var fileMetadatas);
        if (msg.Length > 0) throw new Exception(msg);

        return fileMetadatas
            .GroupBy(file => file.LinkedEntityId)
            .ToDictionary(group => group.Key, group => group.ToArray());
    }

    public async Task DeleteMultipleFilesAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        var msg = _fileRepository.GetByIds(ids, out var files);
        if (msg.Length > 0) throw new Exception(msg);

        var deleteTasks = files.Select(fileMetadata => _seaweedClient.DeleteAsync(
            fileMetadata.Url,
            cancellationToken));

        await Task.WhenAll(deleteTasks);
        msg = _fileRepository.DeleteRange(ids);
        if (msg.Length > 0) throw new Exception(msg);
    }

    public Task<Stream> DownloadFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        return _seaweedClient.DownloadAsync(fileUrl, cancellationToken);
    }

    public string FindFiles(string[] entityIds, out List<FileMetadata> list )
    {
        var msg = _fileRepository.GetByLinkedEntityIds(entityIds, out  list);
        if (msg.Length > 0) throw new Exception(msg);

        return "";
    }
}
