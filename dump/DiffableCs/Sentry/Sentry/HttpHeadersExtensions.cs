namespace Sentry;

[Extension]
internal static class HttpHeadersExtensions
{

	[Extension]
	[NullableContext(2)]
	internal static RedactedHeaders ToRedactedHeaders(Dictionary<String, String> headers) { }

}
