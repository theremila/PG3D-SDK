namespace MoonSharp.Interpreter.Diagnostics;

internal class PerformanceStatistics
{
	private static IPerformanceStopwatch[] m_GlobalStopwatches; //Field offset: 0x0
	private IPerformanceStopwatch[] m_Stopwatches; //Field offset: 0x10
	private bool m_Enabled; //Field offset: 0x18

	public bool Enabled
	{
		 get { } //Length: 5
		 set { } //Length: 715
	}

	private static PerformanceStatistics() { }

	public PerformanceStatistics() { }

	public bool get_Enabled() { }

	public PerformanceResult GetPerformanceCounterResult(PerformanceCounter pc) { }

	public string GetPerformanceLog() { }

	public void set_Enabled(bool value) { }

	internal static IDisposable StartGlobalStopwatch(PerformanceCounter pc) { }

	internal IDisposable StartStopwatch(PerformanceCounter pc) { }

}
