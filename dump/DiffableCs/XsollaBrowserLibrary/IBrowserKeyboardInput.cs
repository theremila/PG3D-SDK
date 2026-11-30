//Type is in global namespace

internal interface IBrowserKeyboardInput
{

	public IBrowserCommand KeyDown(string key, Action<String> callback = null) { }

	public IBrowserCommand KeyUp(string key, Action<String> callback = null) { }

	public IBrowserCommand PressKey(string key, Action<String> callback = null) { }

}
