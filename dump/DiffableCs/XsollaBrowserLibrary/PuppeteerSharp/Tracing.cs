namespace PuppeteerSharp;

internal class Tracing : ITracing
{
	private static readonly List<String> _defaultCategories; //Field offset: 0x0
	private readonly CDPSession _client; //Field offset: 0x10
	private readonly ILogger _logger; //Field offset: 0x18

	private static Tracing() { }

	internal Tracing(CDPSession client) { }

}
