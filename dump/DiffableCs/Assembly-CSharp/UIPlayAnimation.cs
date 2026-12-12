//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Animation")]
[ExecuteInEditMode]
public class UIPlayAnimation : MonoBehaviour
{
	public static UIPlayAnimation current; //Field offset: 0x0
	public Animation target; //Field offset: 0x20
	public Animator animator; //Field offset: 0x28
	public string clipName; //Field offset: 0x30
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x38
	public 上七七丑丂丌下丛丌 playDirection; //Field offset: 0x3C
	public bool resetOnPlay; //Field offset: 0x40
	public bool clearSelection; //Field offset: 0x41
	public 丕丅丅丝丌丌丘丌东 ifDisabledOnPlay; //Field offset: 0x44
	public 东七上世丙下与丌丁 disableWhenFinished; //Field offset: 0x48
	public List<EventDelegate> onFinished; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x60
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x68
	private bool 丞丑丕丂业丐且丐丈; //Field offset: 0x69
	private bool 丌丞三丅丑丕三丞一; //Field offset: 0x6A

	private bool 业世丞丌世一一丛万
	{
		private get { } //Length: 17
	}

	public UIPlayAnimation() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnDrop(GameObject 丂丄丝丂业一丝丆丟) { }

	private void OnEnable() { }

	private void OnHover(bool 业世丐东丐丗丞万丌) { }

	private void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	private void OnSelect(bool 丅丌丌丈万业丆且七) { }

	public void Play(bool 丌丆业丟七丅丐丁专) { }

	public void Play(bool 丌丆业丟七丅丐丁专, bool 丅且丂丞不丘丌丕丝) { }

	public void PlayForward() { }

	public void PlayReverse() { }

	private void Start() { }

	private void 三世丌丌丛不丄专丅() { }

	private void 丌丌丝上丙专丌丑下() { }

	private void 且世丌丐下三丈与丟() { }

	private void 丛丏丄丅丟丞丏丕丆() { }

	private bool 丛且万与上丟丄丟一() { }

}
