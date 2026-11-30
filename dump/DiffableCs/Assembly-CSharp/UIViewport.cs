//Type is in global namespace

[AddComponentMenu("NGUI/UI/Viewport Camera")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UIViewport : MonoBehaviour
{
	public Camera sourceCamera; //Field offset: 0x20
	[Header("if no source camera")]
	public UIRect sourceRect; //Field offset: 0x28
	public Transform topLeft; //Field offset: 0x30
	public Transform bottomRight; //Field offset: 0x38
	public float fullSize; //Field offset: 0x40
	public bool disableChangeCameraState; //Field offset: 0x44
	private Camera 丁丞丁七丂丈东丅业; //Field offset: 0x48

	public UIViewport() { }

	private void LateUpdate() { }

	private void Start() { }

}
