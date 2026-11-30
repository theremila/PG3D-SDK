//Type is in global namespace

internal class NavigationCommands : IBrowserNavigation
{
	internal class GoBackCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoBackCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<String> callback; //Field offset: 0x10

		public GoBackCommand(Action<String> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	internal class GoForwardCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoForwardCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<String> callback; //Field offset: 0x10

		public GoForwardCommand(Action<String> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	internal class GoToCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoToCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<String> callback; //Field offset: 0x10
		private readonly string url; //Field offset: 0x18

		public GoToCommand(string url, Action<String> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	internal class SetOnAlertListenerCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public SetOnAlertListenerCommand <>4__this; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<Dialog> callback; //Field offset: 0x10

		public SetOnAlertListenerCommand(Action<Dialog> callback = null) { }

		[CompilerGenerated]
		private void <IBrowserCommand.Perform>b__2_0(object sender, DialogEventArgs args) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	internal class SetOnPopupListenerCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public SetOnPopupListenerCommand <>4__this; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<String> callback; //Field offset: 0x10

		public SetOnPopupListenerCommand(Action<String> callback = null) { }

		[CompilerGenerated]
		private void <IBrowserCommand.Perform>b__2_0(object sender, PopupEventArgs args) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	internal class UrlCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public UrlCommand <>4__this; //Field offset: 0x20
			public IPage browserPage; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private Action<String> _callback; //Field offset: 0x10

		public UrlCommand(Action<String> callback) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}


	public NavigationCommands() { }

	private override IBrowserCommand IBrowserNavigation.Back(Action<String> callback) { }

	private override IBrowserCommand IBrowserNavigation.Forward(Action<String> callback) { }

	private override IBrowserCommand IBrowserNavigation.GetUrl(Action<String> callback) { }

	private override IBrowserCommand IBrowserNavigation.To(string url, Action<String> callback) { }

	public override IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public override IBrowserCommand SetOnPopupListener(Action<String> callback) { }

}
