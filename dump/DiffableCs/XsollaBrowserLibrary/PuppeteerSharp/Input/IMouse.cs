namespace PuppeteerSharp.Input;

internal interface IMouse
{

	public Task ClickAsync(decimal x, decimal y, ClickOptions options = null) { }

	public Task MoveAsync(decimal x, decimal y, MoveOptions options = null) { }

}
