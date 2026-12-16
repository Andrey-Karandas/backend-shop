using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly AppDbContext _context;

        public BasketRepository(AppDbContext context)
        {
            _context = context;
        }

        public Basket GetBasketByCustomerId(int customerId)
        {
            return _context.Baskets.FirstOrDefault(b => b.CustomerId == customerId);
        }

        public void CreateBasket(Basket basket)
        {
            _context.Baskets.Add(basket);
            _context.SaveChanges();
        }

        public bool BasketDetailsExists(int basketId, int productId)
        {
            return _context.BasketDetails
                .Any(d => d.BasketId == basketId && d.ProductId == productId);
        }

        public void AddBasketDetails(BasketDetails basketDetails)
        {
            _context.BasketDetails.Add(basketDetails);
            _context.SaveChanges();
        }

        public IEnumerable<Product> GetProductsByCustomerId(int customerId)
        {
            return _context.Baskets
                .Where(b => b.CustomerId == customerId)
                .Join(_context.BasketDetails,
                    b => b.BasketId,
                    d => d.BasketId,
                    (b, d) => d)
                .Join(_context.Products,
                    d => d.ProductId,
                    p => p.Id,
                    (d, p) => p)
                .ToList();
        }
    }
}