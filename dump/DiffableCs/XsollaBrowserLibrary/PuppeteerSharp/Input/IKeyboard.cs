namespace PuppeteerSharp.Input;

internal interface IKeyboard
{

	public Task DownAsync(string key, DownOptions options = null) { }

	public Task PressAsync(string key, PressOptions options = null) { }

	public Task UpAsync(string key) { }

}
