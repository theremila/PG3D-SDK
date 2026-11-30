namespace UnityEngine.Purchasing.PaymentProviderService;

internal interface IPaymentProviderService
{

	public Task<ValueTuple`2<List`1<String>, Boolean>> GetEligiblePaymentProviders() { }

	public Task<List`1<OrderData>> GetEntitledOrders() { }

	public Task<OrderData> GetOrder(string orderId) { }

	public Task<OrderData> GetUrl(string catalogListingId, string displayName, string locale, string currencyCode, string country, PlayerIdentity playerIdentity, string paymentProviderOverride, string customReferenceId, IReadOnlyDictionary<String, String> customMetadata, DeviceInfo deviceInfo, IReadOnlyList<PaymentProviderToken> paymentProviderTokens = null) { }

	public Task<String> RegisterLinkOutSession(PlayerIdentity playerIdentity, DeviceInfo deviceInfo = null) { }

	public Task<OrderData> UpdateOrder(string orderId, UpdateOrderStatus status) { }

}
