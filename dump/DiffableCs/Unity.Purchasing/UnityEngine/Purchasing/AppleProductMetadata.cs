namespace UnityEngine.Purchasing;

public class AppleProductMetadata : ProductMetadata
{
	[CompilerGenerated]
	private readonly bool <isFamilyShareable>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IAppleSubscriptionInfo <subscriptionInfo>k__BackingField; //Field offset: 0x48

	internal AppleProductMetadata(ProductMetadata baseProductMetadata, bool isFamilyShareable, IAppleSubscriptionInfo subscriptionInfo = null) { }

	internal AppleProductMetadata(string priceString, string title, string description, string currencyCode, decimal localizedPrice, bool isFamilyShareable, IAppleSubscriptionInfo subscriptionInfo = null) { }

}
