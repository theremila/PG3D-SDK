//Type is in global namespace

public interface IXsollaBrowserKeyboardInput
{

	public void KeyDown(string key, Action<String> callback = null) { }

	public void KeyUp(string key, Action<String> callback = null) { }

	public void PressKey(string key, Action<String> callback = null) { }

}
