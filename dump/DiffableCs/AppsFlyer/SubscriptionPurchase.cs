//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class SubscriptionPurchase
{
	public string acknowledgementState; //Field offset: 0x10
	public CanceledStateContext canceledStateContext; //Field offset: 0x18
	public ExternalAccountIdentifiers externalAccountIdentifiers; //Field offset: 0x20
	public string kind; //Field offset: 0x28
	public string latestOrderId; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<SubscriptionPurchaseLineItem> lineItems; //Field offset: 0x38
	public string linkedPurchaseToken; //Field offset: 0x40
	public PausedStateContext pausedStateContext; //Field offset: 0x48
	public string regionCode; //Field offset: 0x50
	public string startTime; //Field offset: 0x58
	public SubscribeWithGoogleInfo subscribeWithGoogleInfo; //Field offset: 0x60
	public string subscriptionState; //Field offset: 0x68
	public TestPurchase testPurchase; //Field offset: 0x70

	public SubscriptionPurchase() { }

}
