//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Interaction/Button Zoom Mini Map")]
public class UIButtonZoom : MonoBehaviour
{
	public bool zoomIn; //Field offset: 0x20
	public bool isMinimap; //Field offset: 0x21
	public float amount; //Field offset: 0x24

	public UIButtonZoom() { }

	private void OnClick() { }

}
