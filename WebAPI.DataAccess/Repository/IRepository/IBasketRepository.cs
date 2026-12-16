using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository.IRepository
{
    public interface IBasketRepository
    {
        Basket GetBasketByCustomerId(int customerId);

        void CreateBasket(Basket basket);

        bool BasketDetailsExists(int basketId, int productId);

        void AddBasketDetails(BasketDetails basketDetails);

        IEnumerable<Product> GetProductsByCustomerId(int customerId);
    }
}