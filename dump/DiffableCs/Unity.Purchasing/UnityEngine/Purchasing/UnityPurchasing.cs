namespace UnityEngine.Purchasing;

[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
public class UnityPurchasing
{
	internal static ConfigurationBuilder m_ConfigurationBuilder; //Field offset: 0x0
	internal static IStoreListener m_StoreListener; //Field offset: 0x8
	internal static bool shouldFetchProductsAtInit; //Field offset: 0x10
	private static bool isInitialized; //Field offset: 0x11
	internal static PurchasingManager m_PurchasingManager; //Field offset: 0x18

	private static UnityPurchasing() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
