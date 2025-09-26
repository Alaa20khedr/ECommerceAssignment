using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Test
{
    public class ProductRepository
    {
        private readonly IProductRepository _repository;

        public ProductRepository(IProductRepository repository)
        {
            _repository = repository;
        }

        public Product Create(ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                ProductCode = dto.ProductCode
            };
            return _repository.Add(product);
        }
    }

}
