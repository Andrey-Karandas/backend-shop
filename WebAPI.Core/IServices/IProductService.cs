using System.Collections.Generic;
using WebAPI.Models.Entities;

namespace WebAPI.Core.IServices
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProduct();
    }
}
