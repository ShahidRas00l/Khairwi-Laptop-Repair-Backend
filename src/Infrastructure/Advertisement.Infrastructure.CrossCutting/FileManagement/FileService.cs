using Advertisement.Application.Contracts.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Advertisement.Infrastructure.CrossCutting.FileManagement
{
    public class FileService(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor) : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment = webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<(bool Success, string Message, string Url)> UploadFileAsync(IFormFile file, string folderName)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return (false, "No file provided.", null);
                }

                // Ensure the folder exists in the wwwroot directory
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, folderName);
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate a unique file name to avoid overwriting
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Upload the file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // Get the current domain (http/https) and host
                var request = _httpContextAccessor.HttpContext.Request;
                var baseUrl = $"{request.Scheme}://{request.Host}";

                // Construct the full file URL
                var fileUrl = $"{baseUrl}/{folderName}/{fileName}";

                return (true, "File uploaded successfully.", fileUrl);
            }
            catch (Exception ex)
            {
                return (false, $"File upload failed: {ex.Message}", null);
            }
        }
    }
}
