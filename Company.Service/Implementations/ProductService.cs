using AutoMapper;
using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using ECommerce.Repository.Interfaces;
using ECommerce.Service.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.GetRepository<Product>().GetByIdAsync(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _unitOfWork.GetRepository<Product>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto productDto, int userId)
        {
           
            if (await ProductCodeExistsAsync(productDto.ProductCode))
                throw new ArgumentException("Product code already exists");

          
            var user = await _unitOfWork.GetRepository<User>().GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            // Save image
            string imagePath = null;
            if (productDto.Image != null)
            {
                imagePath = await _fileService.SaveImageAsync(productDto.Image);
            }

            // Map to entity
            var product = _mapper.Map<Product>(productDto);
            product.ImagePath = imagePath;
            product.CreatedByUserId = userId;

            var createdProduct = await _unitOfWork.GetRepository<Product>().AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductDto>(createdProduct);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto productDto, int userId)
        {
            var existingProduct = await _unitOfWork.GetRepository<Product>().GetByIdAsync(id);
            if (existingProduct == null)
                throw new ArgumentException("Product not found");

            // Check if user owns the product
            if (existingProduct.CreatedByUserId != userId)
                throw new UnauthorizedAccessException("You can only update your own products");

            // Update image if provided
            if (productDto.Image != null)
            {
                // Delete old image
                if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                    _fileService.DeleteImage(existingProduct.ImagePath);

                existingProduct.ImagePath = await _fileService.SaveImageAsync(productDto.Image);
            }

            // Update other properties
            existingProduct.Name = productDto.Name;
            existingProduct.Category = productDto.Category;
            existingProduct.Price = productDto.Price;
            existingProduct.MinimumQuantity = productDto.MinimumQuantity;
            existingProduct.DiscountRate = productDto.DiscountRate;
          

            await _unitOfWork.GetRepository<Product>().UpdateAsync(existingProduct);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductDto>(existingProduct);
        }

        public async Task<bool> DeleteProductAsync(int id, int userId)
        {
            var product = await _unitOfWork.GetRepository<Product>().GetByIdAsync(id);
            if (product == null) return false;

            // Check if user owns the product
            if (product.CreatedByUserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own products");

            // Delete associated image
            if (!string.IsNullOrEmpty(product.ImagePath))
                _fileService.DeleteImage(product.ImagePath);

            await _unitOfWork.GetRepository<Product>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProductCodeExistsAsync(string productCode)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .FindAsync(p => p.ProductCode == productCode);
            return products.Any();
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .FindAsync(p => p.Category == category);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetUserProductsAsync(int userId)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .FindAsync(p => p.CreatedByUserId == userId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
    }


}

