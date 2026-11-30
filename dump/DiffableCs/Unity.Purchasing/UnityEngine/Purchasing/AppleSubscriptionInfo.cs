namespace UnityEngine.Purchasing;

internal class AppleSubscriptionInfo : IAppleSubscriptionInfo
{
	[CompilerGenerated]
	private readonly IAppleOffer <IntroductoryOffer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsEligibleForIntroOffer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ReadOnlyCollection<IAppleOffer> <PromotionalOffers>k__BackingField; //Field offset: 0x20

	internal AppleSubscriptionInfo(IAppleOffer introductoryOffer, bool isEligibleForIntroOffer, ReadOnlyCollection<IAppleOffer> promotionalOffers) { }

}
