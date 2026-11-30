namespace UnityEngine.Purchasing.PaymentProviders;

[Nullable(0)]
[NullableContext(1)]
internal class PaymentProvidersExtendedService : StoreService, IPaymentProvidersExtendedService
{
	private readonly IPaymentProvidersExtendedService m_PaymentProvidersExtendedService; //Field offset: 0x20

	[Preserve]
	internal PaymentProvidersExtendedService(IStoreConnectUseCase connectUseCase, IPaymentProvidersExtendedService paymentProvidersExtendedService, IStoreWrapper storeWrapper) { }

}
