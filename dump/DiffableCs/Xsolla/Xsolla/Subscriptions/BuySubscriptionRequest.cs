namespace Xsolla.Subscriptions;

internal class BuySubscriptionRequest
{
	public string plan_external_id; //Field offset: 0x10
	public PaymentSettings settings; //Field offset: 0x18

	public BuySubscriptionRequest() { }

}
