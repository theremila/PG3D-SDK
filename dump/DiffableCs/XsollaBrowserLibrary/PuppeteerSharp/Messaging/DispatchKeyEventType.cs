namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(StringEnumConverter))]
internal enum DispatchKeyEventType : int
{
	KeyDown = 0,
	RawKeyDown = 1,
	KeyUp = 2,
}
