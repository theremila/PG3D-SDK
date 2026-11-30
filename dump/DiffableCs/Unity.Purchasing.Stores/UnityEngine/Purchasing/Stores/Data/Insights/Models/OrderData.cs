namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

[Nullable(0)]
[NullableContext(1)]
internal sealed class OrderData
{
	[CompilerGenerated]
	private Sku <Sku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private string <StoreTransactionId>k__BackingField; //Field offset: 0x18

	public Sku Sku
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(2)]
	public string StoreTransactionId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public OrderData() { }

	[CompilerGenerated]
	public Sku get_Sku() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_StoreTransactionId() { }

	[CompilerGenerated]
	public void set_Sku(Sku value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_StoreTransactionId(string value) { }

}
