namespace WebAPI.Core.IServices
{
    public interface IBasketService
    {
        void AddProductToBasket(int customerId, int productId);
    }
}