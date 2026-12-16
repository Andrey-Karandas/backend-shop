using WebAPI.Models.Entities;

namespace WebAPI.Core.IServices
{
    public interface IBasketService
    {
        void AddProductToBasket(int customerId, int productId);

        IEnumerable<Product> GetProductsInBasket(int customerId);
    }
}