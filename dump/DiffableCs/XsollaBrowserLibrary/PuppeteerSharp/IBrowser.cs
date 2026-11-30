namespace PuppeteerSharp;

internal interface IBrowser : IDisposable, IAsyncDisposable
{

	public Task CloseAsync() { }

	public Task<IPage> NewPageAsync() { }

}
