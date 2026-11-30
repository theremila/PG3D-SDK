//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Animation")]
[ExecuteInEditMode]
public class UIPlayAnimation : MonoBehaviour
{
	public static UIPlayAnimation current; //Field offset: 0x0
	public Animation target; //Field offset: 0x20
	public Animator animator; //Field offset: 0x28
	public string clipName; //Field offset: 0x30
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x38
	public 且上丕东丟万东丁业 playDirection; //Field offset: 0x3C
	public bool resetOnPlay; //Field offset: 0x40
	public bool clearSelection; //Field offset: 0x41
	public 丈丗丑丌世丕三一不 ifDisabledOnPlay; //Field offset: 0x44
	public 丐三丟丆业不丘丘业 disableWhenFinished; //Field offset: 0x48
	public List<EventDelegate> onFinished; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x60
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x68
	private bool 丐世万丕丈丐下丐下; //Field offset: 0x69
	private bool 上丏且丄丏丕丏业且; //Field offset: 0x6A

	private bool 不与丌与且不东丅且
	{
		private get { } //Length: 17
	}

	public UIPlayAnimation() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnDrop(GameObject 上且不丌万丒丛一丆) { }

	private void OnEnable() { }

	private void OnHover(bool 三丛与业业三丛丒三) { }

	private void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	private void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	public void Play(bool 世业业且业与丟不丛) { }

	public void Play(bool 世业业且业与丟不丛, bool 丛三上丁七丈丘丗丌) { }

	public void PlayForward() { }

	public void PlayReverse() { }

	private void Start() { }

	private void 一丝丗丝丘丂业丞丗() { }

	private void 七丒业专丒万丅丐丅() { }

	private void 丒丝丝丂丌七丐丁丕() { }

	private void 丟丄三世且丅丏且万() { }

	private bool 丟下与丏丒丒丛七丅() { }

}
