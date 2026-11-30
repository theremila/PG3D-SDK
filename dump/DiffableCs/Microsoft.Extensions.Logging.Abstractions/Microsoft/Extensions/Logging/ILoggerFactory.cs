namespace Microsoft.Extensions.Logging;

public interface ILoggerFactory : IDisposable
{

	public ILogger CreateLogger(string categoryName) { }

}
