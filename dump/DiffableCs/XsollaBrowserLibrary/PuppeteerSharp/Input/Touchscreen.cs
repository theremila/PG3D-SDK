namespace PuppeteerSharp.Input;

internal class Touchscreen : ITouchscreen
{
	private readonly CDPSession _client; //Field offset: 0x10
	private readonly Keyboard _keyboard; //Field offset: 0x18

	public Touchscreen(CDPSession client, Keyboard keyboard) { }

}
