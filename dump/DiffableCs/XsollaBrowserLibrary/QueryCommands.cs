//Type is in global namespace

internal class QueryCommands : IBrowserQuery
{
	internal class QueryCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public QueryCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IJSHandle> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action callback; //Field offset: 0x10
		private readonly string script; //Field offset: 0x18

		public QueryCommand(string script, Action callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}


	public QueryCommands() { }

	public override IBrowserCommand RunQuery(string script, Action callback = null) { }

}
