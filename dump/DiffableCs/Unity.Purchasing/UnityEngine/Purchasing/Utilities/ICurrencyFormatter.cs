namespace UnityEngine.Purchasing.Utilities;

[NullableContext(1)]
internal interface ICurrencyFormatter
{

	public string Format(decimal price, string currencyCode, string localeTag) { }

}
