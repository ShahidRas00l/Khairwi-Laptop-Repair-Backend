using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Contracts.Services
{
    public interface IFileService
    {
        Task<(bool Success, string Message, string Url)> UploadFileAsync(IFormFile file, string folderName);
    }
}
