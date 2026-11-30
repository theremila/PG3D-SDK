namespace PuppeteerSharp.PageCoverage;

internal class JSCoverage
{
	private readonly CDPSession _client; //Field offset: 0x10
	private readonly Dictionary<String, String> _scriptURLs; //Field offset: 0x18
	private readonly Dictionary<String, String> _scriptSources; //Field offset: 0x20
	private readonly ILogger _logger; //Field offset: 0x28
	private bool _enabled; //Field offset: 0x30
	private bool _resetOnNavigation; //Field offset: 0x31

	public JSCoverage(CDPSession client) { }

}
