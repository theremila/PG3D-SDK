namespace UnityEngine.Purchasing;

internal struct AppleSubscriptionInfoResponse
{
	public Nullable<AppleOfferInfoResponse> introductoryOffer; //Field offset: 0x0
	public bool isEligibleForIntroOffer; //Field offset: 0x68
	public IList<AppleOfferInfoResponse> promotionalOffers; //Field offset: 0x70

	internal AppleSubscriptionInfoResponse(Nullable<AppleOfferInfoResponse> introductoryOffer, bool isEligibleForIntroOffer, IList<AppleOfferInfoResponse> promotionalOffers) { }

}
