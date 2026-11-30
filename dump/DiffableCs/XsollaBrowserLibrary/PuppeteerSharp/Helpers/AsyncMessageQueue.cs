namespace PuppeteerSharp.Helpers;

internal class AsyncMessageQueue : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public MessageTask callback; //Field offset: 0x10
		public ConnectionResponse obj; //Field offset: 0x18
		public AsyncMessageQueue <>4__this; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <Enqueue>b__0() { }

		internal void <Enqueue>b__1(Task t) { }

		internal void <Enqueue>b__2(Task _) { }

	}

	private readonly List<MessageTask> _pendingTasks; //Field offset: 0x10
	private readonly bool _enqueueAsyncMessages; //Field offset: 0x18
	private readonly ILogger _logger; //Field offset: 0x20
	private bool _disposed; //Field offset: 0x28

	public AsyncMessageQueue(bool enqueueAsyncMessages, ILogger logger = null) { }

	public override void Dispose() { }

	public void Enqueue(MessageTask callback, ConnectionResponse obj) { }

	private static void HandleAsyncMessage(MessageTask callback, ConnectionResponse obj) { }

}
