namespace UnityEngine.Purchasing.Stores;

[NullableContext(2)]
internal interface IStoreLocationContext
{

	public string CountryCode
	{
		 set { } //Length: 0
	}

	public string CurrencyCode
	{
		 set { } //Length: 0
	}

	public void set_CountryCode(string value) { }

	public void set_CurrencyCode(string value) { }

	public void SetFromStorefront(string alpha3CountryCode, string currencyCode) { }

	public ValueTuple<String, String> Snapshot() { }

}
