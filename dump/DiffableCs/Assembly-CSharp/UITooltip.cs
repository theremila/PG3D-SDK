//Type is in global namespace

[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	protected static UITooltip 丒丝丄东下丘丞丄丝; //Field offset: 0x0
	public Camera uiCamera; //Field offset: 0x20
	public UILabel text; //Field offset: 0x28
	public GameObject tooltipRoot; //Field offset: 0x30
	public UISprite background; //Field offset: 0x38
	public float appearSpeed; //Field offset: 0x40
	public bool scalingTransitions; //Field offset: 0x44
	protected GameObject 丅且丁丟业丄世专丞; //Field offset: 0x48
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x50
	protected float 不七七万丗专丁三世; //Field offset: 0x58
	protected float 且七丟且丆丛不丐万; //Field offset: 0x5C
	protected Vector3 丂业世丙丆丐丙丞业; //Field offset: 0x60
	protected Vector3 丙丙丅丄一丝业丆丅; //Field offset: 0x6C
	protected UIWidget[] 丛丕丆东丁丅三不丂; //Field offset: 0x78

	public static bool 丐丑丒下丁丞上上丑
	{
		 get { } //Length: 160
	}

	public UITooltip() { }

	private void Awake() { }

	public static bool get_isVisible() { }

	public static void Hide() { }

	private void OnDestroy() { }

	public static void Show(string 丘业丑丕丕丅丙与不) { }

	[Obsolete("Use UITooltip.Show instead")]
	public static void ShowText(string 丘业丑丕丕丅丙与不) { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 与下上丐丁上七不三(string 丂丒丛七东丗丝丛丗) { }

	protected override void 专世业丗丏世丐丟丞(float 丟不丏丐三丈丏不业) { }

}
