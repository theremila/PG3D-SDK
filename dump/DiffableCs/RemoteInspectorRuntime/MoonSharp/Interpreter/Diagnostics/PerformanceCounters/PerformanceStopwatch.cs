namespace MoonSharp.Interpreter.Diagnostics.PerformanceCounters;

internal class PerformanceStopwatch : IDisposable, IPerformanceStopwatch
{
	private Stopwatch m_Stopwatch; //Field offset: 0x10
	private int m_Count; //Field offset: 0x18
	private int m_Reentrant; //Field offset: 0x1C
	private PerformanceCounter m_Counter; //Field offset: 0x20

	public PerformanceStopwatch(PerformanceCounter perfcounter) { }

	public override void Dispose() { }

	public override PerformanceResult GetResult() { }

	public override IDisposable Start() { }

}
