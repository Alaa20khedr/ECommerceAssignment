
using ECommerce.Service.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace ECommerce.Service.Implementations
{
        public class FileService : IFileService
        {
            private readonly IHostEnvironment _hostEnvironment;
            private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FileService(IHostEnvironment hostEnvironment, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _hostEnvironment = hostEnvironment;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

            public async Task<string> SaveImageAsync(IFormFile imageFile )
            {
                if (imageFile == null || imageFile.Length == 0)
                    return null;

                var uploadsFolder = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", "images", "products");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }
            var request = _httpContextAccessor.HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return $"{baseUrl}/images/products/{uniqueFileName}";
        }

            public bool DeleteImage(string imagePath)
            {
                if (string.IsNullOrEmpty(imagePath))
                    return false;

                var fullPath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot", imagePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
                return false;
            }

            public string GetImagePath(string imageName)
            {
                return $"/images/products/{imageName}";
            }
        }
    }


