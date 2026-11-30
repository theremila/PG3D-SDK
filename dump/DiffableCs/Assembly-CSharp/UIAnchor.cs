//Type is in global namespace

[AddComponentMenu("NGUI/UI/Anchor")]
[ExecuteInEditMode]
public class UIAnchor : MonoBehaviour
{
	internal enum 丟一丅丏世七三丟丟 : int
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8,
	}

	public Camera uiCamera; //Field offset: 0x20
	public GameObject container; //Field offset: 0x28
	public 丟一丅丏世七三丟丟 side; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeOffset; //Field offset: 0x38
	public Vector2 pixelOffset; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x48
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x50
	private Animation 三丟丐一丏丑七丄且; //Field offset: 0x58
	private Rect 专丘不丗下东下且丙; //Field offset: 0x60
	private UIRoot 且丘万丞丛且丈一丁; //Field offset: 0x70
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x78

	public UIAnchor() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 不下不丞七上丆东丂() { }

}
