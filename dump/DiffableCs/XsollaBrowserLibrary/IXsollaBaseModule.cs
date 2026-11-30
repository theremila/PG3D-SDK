//Type is in global namespace

public interface IXsollaBaseModule : IDisposable
{

	public event Action<String> LogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_LogEvent(Action<String> value) { }

	[CompilerGenerated]
	public void remove_LogEvent(Action<String> value) { }

	public void SetDriver(IBrowserDriver driver) { }

}
