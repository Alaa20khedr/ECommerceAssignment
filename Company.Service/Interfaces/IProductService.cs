using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> CreateProductAsync(CreateProductDto productDto, int userId);
        Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto productDto, int userId);
        Task<bool> DeleteProductAsync(int id, int userId);
        Task<bool> ProductCodeExistsAsync(string productCode);
        Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category);
        Task<IEnumerable<ProductDto>> GetUserProductsAsync(int userId);
    }
}
