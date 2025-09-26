using ECommerce.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Test
{
    public interface IProductRepository
    {
        Product Add(Product product);
    }
}
