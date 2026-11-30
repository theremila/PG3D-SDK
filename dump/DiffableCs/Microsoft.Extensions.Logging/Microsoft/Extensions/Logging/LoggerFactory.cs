namespace Microsoft.Extensions.Logging;

public class LoggerFactory : ILoggerFactory, IDisposable
{
	private struct ProviderRegistration
	{
		public ILoggerProvider Provider; //Field offset: 0x0
		public bool ShouldDispose; //Field offset: 0x8

	}

	private static readonly LoggerRuleSelector RuleSelector; //Field offset: 0x0
	private readonly Dictionary<String, Logger> _loggers; //Field offset: 0x10
	private readonly List<ProviderRegistration> _providerRegistrations; //Field offset: 0x18
	private readonly object _sync; //Field offset: 0x20
	private bool _disposed; //Field offset: 0x28
	private IDisposable _changeTokenRegistration; //Field offset: 0x30
	private LoggerFilterOptions _filterOptions; //Field offset: 0x38
	private LoggerExternalScopeProvider _scopeProvider; //Field offset: 0x40

	private static LoggerFactory() { }

	public LoggerFactory() { }

	public LoggerFactory(IEnumerable<ILoggerProvider> providers) { }

	public LoggerFactory(IEnumerable<ILoggerProvider> providers, IOptionsMonitor<LoggerFilterOptions> filterOption) { }

	private void AddProviderRegistration(ILoggerProvider provider, bool dispose) { }

	private ValueTuple<MessageLogger[], ScopeLogger[]> ApplyFilters(LoggerInformation[] loggers) { }

	protected override bool CheckDisposed() { }

	public override ILogger CreateLogger(string categoryName) { }

	private LoggerInformation[] CreateLoggers(string categoryName) { }

	public override void Dispose() { }

	private void RefreshFilters(LoggerFilterOptions filterOptions) { }

}
