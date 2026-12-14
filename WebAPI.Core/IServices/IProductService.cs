using System.Collections.Generic;
using WebAPI.Models.DTOs.Products;

namespace WebAPI.Core.IServices
{
    public interface IProductService
    {
        IEnumerable<ProductResponse> GetAllProduct();
    }
}
