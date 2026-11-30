namespace PuppeteerSharp.Helpers;

internal class DeferredTaskQueue
{
	private readonly List<Task> _pendingTasks; //Field offset: 0x10

	public DeferredTaskQueue() { }

}
