using Advertisement.Application.Contracts.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Advertisement.Infrastructure.Persistence.Services;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public FileService(
        IWebHostEnvironment webHostEnvironment,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _webHostEnvironment = webHostEnvironment;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public async Task<(bool Success, string Message, string Url)> UploadFileAsync(IFormFile file, string folderName)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return (false, "No file provided.", null);
            }

            // Resolve base upload path from config or default
            var basePath = _configuration["UploadSettings:BasePath"] ?? Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads");
            var publicBaseUrl = _configuration["UploadSettings:PublicBaseUrl"] ?? "https://72.61.144.182/uploads";

            // Create folder if it doesn't exist
            var targetFolder = Path.Combine(basePath, folderName);
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(targetFolder, fileName);

            // Save the file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Build the public URL
            string fileUrl = $"{publicBaseUrl}/{folderName}/{fileName}";

            return (true, "File uploaded successfully.", fileUrl);
        }
        catch (Exception ex)
        {
            return (false, $"File upload failed: {ex.Message}", ex.Message);
        }
    }
}
