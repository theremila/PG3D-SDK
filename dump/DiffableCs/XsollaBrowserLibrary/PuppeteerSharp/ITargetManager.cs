namespace PuppeteerSharp;

internal interface ITargetManager
{

	public event EventHandler<TargetChangedArgs> TargetAvailable
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<TargetChangedArgs> TargetChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<TargetChangedArgs> TargetDiscovered
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<TargetChangedArgs> TargetGone
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_TargetAvailable(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void add_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void add_TargetDiscovered(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void add_TargetGone(EventHandler<TargetChangedArgs> value) { }

	public void AddTargetInterceptor(CDPSession session, TargetInterceptor interceptor) { }

	public ConcurrentDictionary<String, Target> GetAvailableTargets() { }

	public Task InitializeAsync() { }

	[CompilerGenerated]
	public void remove_TargetAvailable(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void remove_TargetChanged(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void remove_TargetDiscovered(EventHandler<TargetChangedArgs> value) { }

	[CompilerGenerated]
	public void remove_TargetGone(EventHandler<TargetChangedArgs> value) { }

	public void RemoveTargetInterceptor(CDPSession session, TargetInterceptor interceptor) { }

}
