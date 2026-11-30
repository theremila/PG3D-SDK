namespace PuppeteerSharp.Helpers;

internal class TempDirectory : IDisposable
{
	[CompilerGenerated]
	private struct <DeleteAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <retryDelay>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private Task _deleteTask; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x18

	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TempDirectory() { }

	public TempDirectory(string path) { }

	public Task DeleteAsync(CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeleteAsync>d__11))]
	private static Task DeleteAsync(string path, CancellationToken cancellationToken = null) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public string get_Path() { }

	public virtual string ToString() { }

}
