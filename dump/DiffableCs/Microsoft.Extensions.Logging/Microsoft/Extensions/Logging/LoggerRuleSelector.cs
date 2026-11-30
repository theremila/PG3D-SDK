namespace Microsoft.Extensions.Logging;

internal class LoggerRuleSelector
{
	private static readonly Char[] WildcardChar; //Field offset: 0x0

	private static LoggerRuleSelector() { }

	public LoggerRuleSelector() { }

	private static bool IsBetter(LoggerFilterRule rule, LoggerFilterRule current, string logger, string category) { }

	public void Select(LoggerFilterOptions options, Type providerType, string category, out Nullable<LogLevel>& minLevel, out Func<String, String, LogLevel, Boolean>& filter) { }

}
