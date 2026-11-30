namespace PuppeteerSharp.Transport;

internal sealed class WebSocketFactory : MulticastDelegate
{

	public WebSocketFactory(object object, IntPtr method) { }

	public override Task<WebSocket> Invoke(Uri url, IConnectionOptions options, CancellationToken cancellationToken) { }

}
