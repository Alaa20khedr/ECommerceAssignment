using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Data.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Product code is required")]
        public string ProductCode { get; set; } // should be unique (DB constraint)

        [Required(ErrorMessage = "Product name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Image path is required")]
        public string ImagePath { get; set; } // saved in local storage

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Minimum quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimum quantity must be at least 1")]
        public int MinimumQuantity { get; set; }

        [Required(ErrorMessage = "Discount rate is required")]
        [Range(0, 100, ErrorMessage = "Discount rate must be between 0 and 100")]
        public double DiscountRate { get; set; }

        [Required(ErrorMessage = "CreatedByUserId is required")]
        public int CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; }
    }

}
