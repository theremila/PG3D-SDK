namespace UsingTheirs.RemoteInspector;

public class ScreenSettings : MonoBehaviour
{
	public Vector2Int screenResolution; //Field offset: 0x20
	public bool fullScreen; //Field offset: 0x28
	public bool applyScreenResolution; //Field offset: 0x29
	public bool updateScreenResolution; //Field offset: 0x2A

	public ScreenSettings() { }

	private void Update() { }

}
