//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour
{
	internal enum 业丙业丈丙三下丗丙 : int
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3,
	}

	public static 丞丛与丝丒丆上丘不<UIKeyNavigation> list; //Field offset: 0x0
	public static int mLastFrame; //Field offset: 0x8
	public 业丙业丈丙三下丗丙 constraint; //Field offset: 0x20
	public GameObject onUp; //Field offset: 0x28
	public GameObject onDown; //Field offset: 0x30
	public GameObject onLeft; //Field offset: 0x38
	public GameObject onRight; //Field offset: 0x40
	public GameObject onClick; //Field offset: 0x48
	public GameObject onTab; //Field offset: 0x50
	public bool startsSelected; //Field offset: 0x58
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x59

	public bool 万一七专丄丒业丝丁
	{
		 get { } //Length: 301
	}

	public static UIKeyNavigation 万与七丕丟丝万丒世
	{
		 get { } //Length: 165
	}

	private static UIKeyNavigation() { }

	public UIKeyNavigation() { }

	public GameObject Get(Vector3 丝丆丄上丛丆丑不万, float 丈丞丗丞丞丂世丆丒 = 1, float 丅三丟丌不丙丙丆世 = 1) { }

	public static UIKeyNavigation get_current() { }

	public bool get_isColliderEnabled() { }

	public GameObject GetDown() { }

	public GameObject GetLeft() { }

	public GameObject GetRight() { }

	public GameObject GetUp() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void OnKey(KeyCode 丞丝丒万丄上丒丅丑) { }

	public override void OnNavigate(KeyCode 丞丝丒万丄上丒丅丑) { }

	private void Start() { }

	private static bool 万世业下丑世下业东(GameObject 上且不丌万丒丛一丆) { }

	protected static Vector3 不丅丏丛业七七且下(GameObject 上且不丌万丒丛一丆) { }

}
