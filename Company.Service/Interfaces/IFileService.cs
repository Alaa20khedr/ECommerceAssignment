using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile imageFile);
        bool DeleteImage(string imagePath);
        string GetImagePath(string imageName);
    }
}
