using STM.Application.Common.Interfaces;
using STM.Application.Contracts.File;

namespace STM.Application.Services;

public interface IFileService
{
    Task<string> UploadFileAsync(UploadFileRequest request);
    Task<IEnumerable<FileMetadataVm>> UploadMultipleFilesAsync(UploadMultipleFilesRequest request);
    Task DeleteMultipleFilesAsync(DeleteMultipleFilesRequest request);
}

public class FileService : IFileService
{
    private readonly IFileManager _fileManager;

    public FileService(IFileManager fileManager)
    {
        _fileManager = fileManager;
    }

    public Task<string> UploadFileAsync(UploadFileRequest request)
    {
        return _fileManager.UploadFileAsync(request.Stream, request.FileName);
    }

    public async Task<IEnumerable<FileMetadataVm>> UploadMultipleFilesAsync(UploadMultipleFilesRequest request)
    {
        var uploadFiles = request.Files
            .Select(data => (data.Stream, data.FileName, data.ContentType, data.Length))
            .ToArray();
        var result = await _fileManager.UploadMultipleFilesAsync(request.EntityId, uploadFiles);

        return result.Select(f => new FileMetadataVm(
            f.Id,
            f.Url,
            f.OriginalFileName,
            f.MimeType,
            f.FileSize));
    }

    public Task DeleteMultipleFilesAsync(DeleteMultipleFilesRequest request)
    {
        return _fileManager.DeleteMultipleFilesAsync(request.FileIds);
    }
}
