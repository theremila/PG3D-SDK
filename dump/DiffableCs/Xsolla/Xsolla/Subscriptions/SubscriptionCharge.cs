namespace Xsolla.Subscriptions;

public class SubscriptionCharge
{
	public float amount; //Field offset: 0x10
	public Nullable<Single> amount_with_promotion; //Field offset: 0x14
	public string currency; //Field offset: 0x20

	public SubscriptionCharge() { }

}
