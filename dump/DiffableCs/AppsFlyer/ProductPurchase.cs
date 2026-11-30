//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class ProductPurchase
{
	public string kind; //Field offset: 0x10
	public string purchaseTimeMillis; //Field offset: 0x18
	public int purchaseState; //Field offset: 0x20
	public int consumptionState; //Field offset: 0x24
	public string developerPayload; //Field offset: 0x28
	public string orderId; //Field offset: 0x30
	public int purchaseType; //Field offset: 0x38
	public int acknowledgementState; //Field offset: 0x3C
	public string purchaseToken; //Field offset: 0x40
	public string productId; //Field offset: 0x48
	public int quantity; //Field offset: 0x50
	public string obfuscatedExternalAccountId; //Field offset: 0x58
	public string obfuscatedExternalProfil; //Field offset: 0x60
	public string regionCode; //Field offset: 0x68

	public ProductPurchase() { }

}
