namespace UnityEngine.Purchasing.Services;

[Nullable(0)]
[NullableContext(1)]
internal class AppleStoreExtendedService : StoreService, IAppleStoreExtendedService
{
	private readonly ICanMakePaymentsUseCase m_CanMakePaymentsUseCase; //Field offset: 0x20
	private readonly IClearAppleTransactionLogsUseCase m_ClearAppleTransactionLogsUseCase; //Field offset: 0x28
	private readonly ISetAppAccountTokenUseCase m_SetAppAccountTokenUseCase; //Field offset: 0x30
	private readonly IFetchStorefrontUseCase m_FetchStorefrontUseCase; //Field offset: 0x38

	public override bool canMakePayments
	{
		 get { } //Length: 70
	}

	[Preserve]
	internal AppleStoreExtendedService(ICanMakePaymentsUseCase canMakePaymentsUseCase, IClearAppleTransactionLogsUseCase clearAppleTransactionLogsUseCase, ISetAppAccountTokenUseCase setAppAccountTokenUseCase, IFetchStorefrontUseCase fetchStorefrontUseCase, IStoreConnectUseCase connectUseCase, IStoreWrapper storeWrapper) { }

	public override bool get_canMakePayments() { }

}
