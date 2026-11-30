namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IGooglePurchaseConverter
{

	public Task<Order> CreateOrderFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

}
