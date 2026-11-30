namespace UnityEngine.Purchasing.PaymentProviderService.Apis.PaymentProvider;

internal interface IPaymentProviderApiClient
{

	public Task<Response`1<OrderResponse>> GetOrderAsync(GetOrderRequest request, Configuration operationConfiguration = null) { }

	public Task<Response`1<OrderResponse>> InitiatePaymentProviderOrderAsync(InitiatePaymentProviderOrderRequest request, Configuration operationConfiguration = null) { }

	public Task<Response`1<List`1<OrderResponse>>> ListEntitledAsync(ListEntitledRequest request, Configuration operationConfiguration = null) { }

	public Task<Response`1<PaymentProvidersResponse>> ListPaymentProvidersAsync(ListPaymentProvidersRequest request, Configuration operationConfiguration = null) { }

	public Task<Response`1<LinkOutSessionRegisterResponse>> RegisterLinkOutSessionAsync(RegisterLinkOutSessionRequest request, Configuration operationConfiguration = null) { }

	public Task<Response`1<OrderResponse>> UpdateOrderAsync(UpdateOrderRequest request, Configuration operationConfiguration = null) { }

}
