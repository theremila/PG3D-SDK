namespace UnityEngine.Purchasing.Stores.PaymentProviderCurrencyFormatters;

internal sealed class DotNetCurrencyFormatter : ICurrencyFormatter
{

	public DotNetCurrencyFormatter() { }

	[NullableContext(1)]
	public override string Format(decimal price, string currencyCode, string localeTag) { }

}
