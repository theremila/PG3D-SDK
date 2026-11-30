//Type is in global namespace

internal class BaseQueueProxy
{
	protected readonly ConcurrentQueue<IBrowserCommand> commands; //Field offset: 0x10

	public BaseQueueProxy(ConcurrentQueue<IBrowserCommand> commands) { }

	public IBrowserCommand Wrap(IBrowserCommand command) { }

}
