using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using ECommerce.Service.Implementations;
using ECommerce.Service.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ECommerce.Service.Test
{
    public class ProductServiceTests
    {
        [Fact]
        public void CreateProduct_ShouldReturnProductWithId()
        {
            var mockRepo = new Mock<IProductRepository>();
            var service = new ProductRepository(mockRepo.Object);

            var product = new Product { Name = "Test", ProductCode = "P01" };
            mockRepo.Setup(r => r.Add(It.IsAny<Product>())).Returns(product);

            var result = service.Create(new ProductDto { Name = "Test", ProductCode = "P01" });

            Assert.Equal("Test", result.Name);
            Assert.Equal("P01", result.ProductCode);
        }
    }

}