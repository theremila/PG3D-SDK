namespace PuppeteerSharp;

internal interface ICDPConnection
{

	public Task<JObject> SendAsync(string method, object args = null, bool waitForCallback = true) { }

}
