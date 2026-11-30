//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class InAppPurchaseValidationResult : EventArgs
{
	public bool success; //Field offset: 0x10
	public ProductPurchase productPurchase; //Field offset: 0x18
	public ValidationFailureData failureData; //Field offset: 0x20
	public string token; //Field offset: 0x28

	public InAppPurchaseValidationResult() { }

}
