//Type is in global namespace

[AddComponentMenu("NGUI/UI/Anchor")]
[ExecuteInEditMode]
public class UIAnchor : MonoBehaviour
{
	internal enum 且东不万丙丝丕世丏 : int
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
	public 且东不万丙丝丕世丏 side; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeOffset; //Field offset: 0x38
	public Vector2 pixelOffset; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x48
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x50
	private Animation 丘丅三万丛上丂下丝; //Field offset: 0x58
	private Rect 丐不不丞且丆丛东丑; //Field offset: 0x60
	private UIRoot 七丁丗与丟丁丄三三; //Field offset: 0x70
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x78

	public UIAnchor() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 万丗上业丐丑丟丌丐() { }

}
