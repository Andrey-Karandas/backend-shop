using System.Collections.Generic;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.DTOs.Products;

namespace WebAPI.Core
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IEnumerable<ProductResponse> GetAllProduct()
        {
            return _productRepository.GetAll();
        }
    }
}
