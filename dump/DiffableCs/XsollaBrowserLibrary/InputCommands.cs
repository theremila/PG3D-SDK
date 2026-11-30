//Type is in global namespace

internal class InputCommands : IBrowserInput
{
	internal class Keyboard : IBrowserKeyboardInput
	{
		private class KeyDownCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyDownCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private override void MoveNext() { }

				[DebuggerHidden]
				private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<String> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyDownCommand(string key, Action<String> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private override Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class KeyPressedCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyPressedCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private override void MoveNext() { }

				[DebuggerHidden]
				private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<String> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyPressedCommand(string key, Action<String> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private override Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class KeyUpCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyUpCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private override void MoveNext() { }

				[DebuggerHidden]
				private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<String> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyUpCommand(string key, Action<String> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private override Task IBrowserCommand.Perform(IPage browserPage) { }

		}


		public Keyboard() { }

		private override IBrowserCommand IBrowserKeyboardInput.KeyDown(string key, Action<String> callback) { }

		private override IBrowserCommand IBrowserKeyboardInput.KeyUp(string key, Action<String> callback) { }

		private override IBrowserCommand IBrowserKeyboardInput.PressKey(string key, Action<String> callback) { }

	}

	internal class Mouse : IBrowserMouseInput
	{
		private class ClickCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public ClickCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private override void MoveNext() { }

				[DebuggerHidden]
				private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<Decimal, Decimal> callback; //Field offset: 0x10
			private readonly decimal x; //Field offset: 0x18
			private readonly decimal y; //Field offset: 0x28

			public ClickCommand(decimal x, decimal y, Action<Decimal, Decimal> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
			private override Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class MoveToCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public MoveToCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private override void MoveNext() { }

				[DebuggerHidden]
				private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<Decimal, Decimal> callback; //Field offset: 0x10
			private readonly decimal x; //Field offset: 0x18
			private readonly decimal y; //Field offset: 0x28

			public MoveToCommand(decimal x, decimal y, Action<Decimal, Decimal> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
			private override Task IBrowserCommand.Perform(IPage browserPage) { }

		}


		public Mouse() { }

		private override IBrowserCommand IBrowserMouseInput.Click(decimal x, decimal y, Action<Decimal, Decimal> callback) { }

		private override IBrowserCommand IBrowserMouseInput.MoveTo(decimal x, decimal y, Action<Decimal, Decimal> callback) { }

	}

	private IBrowserMouseInput mouse; //Field offset: 0x10
	private IBrowserKeyboardInput keyboard; //Field offset: 0x18

	private override IBrowserKeyboardInput IBrowserInput.Keyboard
	{
		private get { } //Length: 106
	}

	private override IBrowserMouseInput IBrowserInput.Mouse
	{
		private get { } //Length: 106
	}

	public InputCommands() { }

	private override IBrowserKeyboardInput IBrowserInput.get_Keyboard() { }

	private override IBrowserMouseInput IBrowserInput.get_Mouse() { }

}
