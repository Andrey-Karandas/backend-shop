using System.Collections.Generic;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.Core
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IEnumerable<Product> GetAllProduct()
        {
            return _productRepository.GetAll();
        }
    }
}
