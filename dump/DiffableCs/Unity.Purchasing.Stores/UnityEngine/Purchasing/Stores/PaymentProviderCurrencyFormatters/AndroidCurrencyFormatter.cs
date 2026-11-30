namespace UnityEngine.Purchasing.Stores.PaymentProviderCurrencyFormatters;

[Nullable(0)]
[NullableContext(1)]
internal sealed class AndroidCurrencyFormatter : ICurrencyFormatter
{
	private readonly ICurrencyFormatter m_Fallback; //Field offset: 0x10

	[Inject]
	[Preserve]
	public AndroidCurrencyFormatter() { }

	public AndroidCurrencyFormatter(ICurrencyFormatter fallback) { }

	public override string Format(decimal price, string currencyCode, string localeTag) { }

	private static string TryFormatNative(decimal price, string iso, string localeTag) { }

}
