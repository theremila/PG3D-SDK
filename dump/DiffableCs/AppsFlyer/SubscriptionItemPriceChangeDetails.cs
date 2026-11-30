//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class SubscriptionItemPriceChangeDetails
{
	public string expectedNewPriceChargeTime; //Field offset: 0x10
	public Money newPrice; //Field offset: 0x18
	public string priceChangeMode; //Field offset: 0x20
	public string priceChangeState; //Field offset: 0x28

	public SubscriptionItemPriceChangeDetails() { }

}
