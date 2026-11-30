namespace UnityEngine.Purchasing.PaymentProviders;

[Extension]
internal static class GuidExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static string ToFormattedString(Guid guid) { }

}
