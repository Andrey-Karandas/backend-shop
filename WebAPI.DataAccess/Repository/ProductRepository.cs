using System.Collections.Generic;
using System.Linq;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.DTOs.Products;

namespace WebAPI.DataAccess.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ProductResponse> GetAll()
        {
            return _context.Products
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    UnitInStock = p.UnitInStock,
                    ImageUrl = p.ImageUrl,
                    Discount = p.Discount
                })
                .ToList();
        }
    }
}
