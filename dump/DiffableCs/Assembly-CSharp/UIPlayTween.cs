//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour
{
	public static UIPlayTween current; //Field offset: 0x0
	public GameObject tweenTarget; //Field offset: 0x20
	public int tweenGroup; //Field offset: 0x28
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x2C
	public 上七七丑丂丌下丛丌 playDirection; //Field offset: 0x30
	public bool resetOnPlay; //Field offset: 0x34
	public bool resetIfDisabled; //Field offset: 0x35
	public 丕丅丅丝丌丌丘丌东 ifDisabledOnPlay; //Field offset: 0x38
	public 东七上世丙下与丌丁 disableWhenFinished; //Field offset: 0x3C
	public bool includeChildren; //Field offset: 0x40
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x58
	private UITweener[] 丂丂丅丛三丑三丒七; //Field offset: 0x60
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x68
	private int 业丈丅丛丄丂下丕丆; //Field offset: 0x6C
	private bool 丞丑丕丂业丐且丐丈; //Field offset: 0x70
	private UIToggle 丝丁专专专丁丝下丟; //Field offset: 0x78

	public UIPlayTween() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 业世丐东丐丗丞万丌) { }

	private void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	private void OnSelect(bool 丅丌丌丈万业丆且七) { }

	public void Play(bool 丌丆业丟七丅丐丁专) { }

	private void Start() { }

	private void Update() { }

	private void 三世丌丌丛不丄专丅() { }

	private void 丌丌丝上丙专丌丑下() { }

	private void 且世丌丐下三丈与丟() { }

	private void 丛丏丄丅丟丞丏丕丆() { }

}
