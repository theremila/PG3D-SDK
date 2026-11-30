//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class SubscriptionPurchaseLineItem
{
	public AutoRenewingPlan autoRenewingPlan; //Field offset: 0x10
	public DeferredItemReplacement deferredItemReplacement; //Field offset: 0x18
	public string expiryTime; //Field offset: 0x20
	public OfferDetails offerDetails; //Field offset: 0x28
	public PrepaidPlan prepaidPlan; //Field offset: 0x30
	public string productId; //Field offset: 0x38

	public SubscriptionPurchaseLineItem() { }

}
