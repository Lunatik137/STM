using BSS;
using Microsoft.AspNetCore.Mvc;
using STM.Application.Contracts.File;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/files")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload")]
    public async Task<Result> UploadFile(IFormFile file)
    {
        var url = await _fileService.UploadFileAsync(new UploadFileRequest(file.OpenReadStream(), file.FileName));
        return url.ToResultOk();
    }

    [HttpPost("bulkUpload")]
    public async Task<Result> UploadMultipleFiles([FromForm] MultipleFilesData data)
    {
        var request = new UploadMultipleFilesRequest(
            data.EntityId,
            data.Files.Select(f => new FileData(f.OpenReadStream(), f.FileName, f.ContentType, f.Length)));
        var response = await _fileService.UploadMultipleFilesAsync(request);
        return response.ToResultOk();
    }

    public sealed record MultipleFilesData(Guid EntityId, IEnumerable<IFormFile> Files);

    [HttpDelete("bulkDelete")]
    public async Task<Result> DeleteMultipleFiles(DeleteMultipleFilesRequest request)
    {
        await _fileService.DeleteMultipleFilesAsync(request);
        return Result.ResultOk;
    }
}
