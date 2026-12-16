using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.Core
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;

        public BasketService(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public void AddProductToBasket(int customerId, int productId)
        {
            Basket basket = _basketRepository.GetBasketByCustomerId(customerId);

            if (basket is null)
            {
                _basketRepository.CreateBasket(new Basket { CustomerId = customerId });
                basket = _basketRepository.GetBasketByCustomerId(customerId);
            }

            bool exists = _basketRepository.BasketDetailsExists(basket.BasketId, productId);

            if (exists)
            {
                return;
            }

            _basketRepository.AddBasketDetails(new BasketDetails
            {
                BasketId = basket.BasketId,
                ProductId = productId,
                Quantity = 1
            });
        }

        public IEnumerable<Product> GetProductsInBasket(int customerId)
        {
            return _basketRepository.GetProductsByCustomerId(customerId);
        }
    }
}