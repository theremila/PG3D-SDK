namespace MoonSharp.Interpreter.Diagnostics.PerformanceCounters;

internal interface IPerformanceStopwatch
{

	public PerformanceResult GetResult() { }

	public IDisposable Start() { }

}
