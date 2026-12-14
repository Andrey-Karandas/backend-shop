using System.Collections.Generic;
using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository.IRepository
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
    }
}
