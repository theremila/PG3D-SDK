namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal class GoogleOrderInfo : OrderInfo, IGoogleOrderInfo
{
	[CompilerGenerated]
	private string <ObfuscatedAccountId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ObfuscatedProfileId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <OrderId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <PurchaseToken>k__BackingField; //Field offset: 0x40

	public override string ObfuscatedAccountId
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string ObfuscatedProfileId
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GoogleOrderInfo(string receipt, string purchaseToken, string storeName, string obfuscatedAccountId, string obfuscatedProfileId, string orderId) { }

	[CompilerGenerated]
	public override void set_ObfuscatedAccountId(string value) { }

	[CompilerGenerated]
	public override void set_ObfuscatedProfileId(string value) { }

}
