namespace UnityEngine.Purchasing;

internal class GooglePlayStoreChangeSubscriptionService : IGooglePlayStoreChangeSubscriptionService
{
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10

	[Preserve]
	internal GooglePlayStoreChangeSubscriptionService(IGooglePlayStoreService googlePlayStoreService) { }

}
