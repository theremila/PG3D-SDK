//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour
{
	public static UIPlayTween current; //Field offset: 0x0
	public GameObject tweenTarget; //Field offset: 0x20
	public int tweenGroup; //Field offset: 0x28
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x2C
	public 且上丕东丟万东丁业 playDirection; //Field offset: 0x30
	public bool resetOnPlay; //Field offset: 0x34
	public bool resetIfDisabled; //Field offset: 0x35
	public 丈丗丑丌世丕三一不 ifDisabledOnPlay; //Field offset: 0x38
	public 丐三丟丆业不丘丘业 disableWhenFinished; //Field offset: 0x3C
	public bool includeChildren; //Field offset: 0x40
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x58
	private UITweener[] 丑丘丟丛丟丁丆丌丞; //Field offset: 0x60
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x68
	private int 丕丁上丄丅万丏丌丌; //Field offset: 0x6C
	private bool 丐世万丕丈丐下丐下; //Field offset: 0x70
	private UIToggle 业丑丒丙丈东丗丈专; //Field offset: 0x78

	public UIPlayTween() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 三丛与业业三丛丒三) { }

	private void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	private void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	public void Play(bool 世业业且业与丟不丛) { }

	private void Start() { }

	private void Update() { }

	private void 一丝丗丝丘丂业丞丗() { }

	private void 七丒业专丒万丅丐丅() { }

	private void 丒丝丝丂丌七丐丁丕() { }

	private void 丟丄三世且丅丏且万() { }

}
