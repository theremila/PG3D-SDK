namespace PuppeteerSharp.Transport;

internal sealed class TransportFactory : MulticastDelegate
{

	public TransportFactory(object object, IntPtr method) { }

	public override Task<IConnectionTransport> Invoke(Uri url, IConnectionOptions options, CancellationToken cancellationToken) { }

}
