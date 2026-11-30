namespace PuppeteerSharp.Input;

[JsonConverter(typeof(StringEnumConverter), new IL2CPP_TYPE_OBJECT[] {True})]
internal enum MouseButton : int
{
	None = 0,
	Left = 1,
	Right = 2,
	Middle = 3,
}
