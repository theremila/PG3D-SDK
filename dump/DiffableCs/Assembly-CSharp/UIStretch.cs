//Type is in global namespace

[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	internal enum 丑三丁丒东丒丞上不 : int
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Both = 3,
		BasedOnHeight = 4,
		FillKeepingRatio = 5,
		FitInternalKeepingRatio = 6,
	}

	public Camera uiCamera; //Field offset: 0x20
	public GameObject container; //Field offset: 0x28
	public 丑三丁丒东丒丞上不 style; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeSize; //Field offset: 0x38
	public Vector2 initialSize; //Field offset: 0x40
	public Vector2 borderPadding; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x50
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x58
	private UIWidget 丕丅丕丙丄不丄丑三; //Field offset: 0x60
	private UISprite 三丟丛丙丄专不三世; //Field offset: 0x68
	private UIPanel 专丟不丆一七专丛东; //Field offset: 0x70
	private UIRoot 七丁丗与丟丁丄三三; //Field offset: 0x78
	private Animation 丘丅三万丛上丂下丝; //Field offset: 0x80
	private Rect 丐不不丞且丆丛东丑; //Field offset: 0x88
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x98

	public UIStretch() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 万丗上业丐丑丟丌丐() { }

}
