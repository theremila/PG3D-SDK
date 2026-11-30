namespace Microsoft.Extensions.Logging;

public interface ILoggerProvider : IDisposable
{

	public ILogger CreateLogger(string categoryName) { }

}
