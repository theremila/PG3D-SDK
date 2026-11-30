namespace PuppeteerSharp.Transport;

internal sealed class TransportTaskScheduler : MulticastDelegate
{

	public TransportTaskScheduler(object object, IntPtr method) { }

	public override void Invoke(Func<CancellationToken, Task> taskFactory, CancellationToken cancellationToken) { }

}
