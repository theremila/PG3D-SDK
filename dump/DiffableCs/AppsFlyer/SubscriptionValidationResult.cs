//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class SubscriptionValidationResult
{
	public bool success; //Field offset: 0x10
	public SubscriptionPurchase subscriptionPurchase; //Field offset: 0x18
	public ValidationFailureData failureData; //Field offset: 0x20
	public string token; //Field offset: 0x28

	public SubscriptionValidationResult() { }

}
