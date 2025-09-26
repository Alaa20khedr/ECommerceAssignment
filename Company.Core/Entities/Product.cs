using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Data.Entities
{
    public class Product
    {
        public int Id { get; set; } // Primary Key

        public string Category { get; set; }
        public string ProductCode { get; set; } // Unique
        public string Name { get; set; }
        public string ImagePath { get; set; } // Local storage path
        public decimal Price { get; set; }
        public int MinimumQuantity { get; set; }
        public double DiscountRate { get; set; }

        // Foreign Key
        public int CreatedByUserId { get; set; }

        // Navigation Property (Many Products → One User)
        public virtual User CreatedByUser { get; set; }
    }
}
