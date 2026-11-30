namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
internal class FetchStorefrontUseCase : IFetchStorefrontUseCase
{
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Preserve]
	internal FetchStorefrontUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}
