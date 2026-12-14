using System.Collections.Generic;
using WebAPI.Models.DTOs.Products;

namespace WebAPI.DataAccess.Repository.IRepository
{
    public interface IProductRepository
    {
        IEnumerable<ProductResponse> GetAll();
    }
}
