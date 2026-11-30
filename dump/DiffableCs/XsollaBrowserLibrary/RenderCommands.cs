//Type is in global namespace

internal class RenderCommands : IBrowserRender
{
	private class GetScreenshot : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GetScreenshot <>4__this; //Field offset: 0x28
			private TaskAwaiter<Byte[]> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<Byte[]> callback; //Field offset: 0x10

		public GetScreenshot(Action<Byte[]> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	private class ViewportCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public ViewportCommand <>4__this; //Field offset: 0x20
			public IPage browserPage; //Field offset: 0x28
			private TaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly int Width; //Field offset: 0x10
		private readonly int Height; //Field offset: 0x14
		private readonly Action<Int32, Int32> callback; //Field offset: 0x18

		public ViewportCommand(int width, int height, Action<Int32, Int32> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
		private override Task IBrowserCommand.Perform(IPage browserPage) { }

	}


	public RenderCommands() { }

	private override IBrowserCommand IBrowserRender.GetScreenshot(Action<Byte[]> callback) { }

	private override IBrowserCommand IBrowserRender.SetViewport(int Width, int Height, Action<Int32, Int32> callback) { }

}
