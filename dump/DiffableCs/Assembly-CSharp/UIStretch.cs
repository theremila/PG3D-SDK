//Type is in global namespace

[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	internal enum 丄不下丌丁世万下丂 : int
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
	public 丄不下丌丁世万下丂 style; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeSize; //Field offset: 0x38
	public Vector2 initialSize; //Field offset: 0x40
	public Vector2 borderPadding; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x50
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x58
	private UIWidget 丆业丏下万与丐且东; //Field offset: 0x60
	private UISprite 丆丝丞丄专业且丄与; //Field offset: 0x68
	private UIPanel 丈丕丁与不丑业东丁; //Field offset: 0x70
	private UIRoot 且丘万丞丛且丈一丁; //Field offset: 0x78
	private Animation 三丟丐一丏丑七丄且; //Field offset: 0x80
	private Rect 专丘不丗下东下且丙; //Field offset: 0x88
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x98

	public UIStretch() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 不下不丞七上丆东丂() { }

}
