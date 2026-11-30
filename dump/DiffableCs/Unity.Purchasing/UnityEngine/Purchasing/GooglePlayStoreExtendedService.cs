namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayStoreExtendedService : StoreService
{
	private readonly IGooglePlayStoreSetObfuscatedIdUseCase m_GooglePlayStoreSetObfuscatedIdUseCase; //Field offset: 0x20
	private readonly IGooglePlayStoreConnectionUseCase m_GooglePlayStoreConnectionUseCase; //Field offset: 0x28

	[Preserve]
	internal GooglePlayStoreExtendedService(IGooglePlayStoreSetObfuscatedIdUseCase googlePlayStoreSetObfuscatedIdUseCase, IGooglePlayStoreConnectionUseCase googlePlayStoreConnectionUseCase, IStoreConnectUseCase connectUseCase, IStoreWrapper storeWrapper) { }

}
