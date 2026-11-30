namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(2)]
internal class StoreLocationContext : IStoreLocationContext
{
	[Nullable(1)]
	private readonly object m_Lock; //Field offset: 0x10
	private string m_CountryCode; //Field offset: 0x18
	private string m_CurrencyCode; //Field offset: 0x20

	public override string CountryCode
	{
		 set { } //Length: 187
	}

	public override string CurrencyCode
	{
		 set { } //Length: 187
	}

	public StoreLocationContext() { }

	public override void set_CountryCode(string value) { }

	public override void set_CurrencyCode(string value) { }

	public override void SetFromStorefront(string alpha3CountryCode, string currencyCode) { }

	public override ValueTuple<String, String> Snapshot() { }

}
