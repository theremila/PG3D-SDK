//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour
{
	internal enum 丗丈丄不丗丂丌丕丁 : int
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3,
	}

	public static 专丒三丂丘丞三三丂<UIKeyNavigation> list; //Field offset: 0x0
	public static int mLastFrame; //Field offset: 0x8
	public 丗丈丄不丗丂丌丕丁 constraint; //Field offset: 0x20
	public GameObject onUp; //Field offset: 0x28
	public GameObject onDown; //Field offset: 0x30
	public GameObject onLeft; //Field offset: 0x38
	public GameObject onRight; //Field offset: 0x40
	public GameObject onClick; //Field offset: 0x48
	public GameObject onTab; //Field offset: 0x50
	public bool startsSelected; //Field offset: 0x58
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x59

	public static UIKeyNavigation 丑世丌丛丐丝丈且七
	{
		 get { } //Length: 165
	}

	public bool 丝丙专三丛业丐东世
	{
		 get { } //Length: 301
	}

	private static UIKeyNavigation() { }

	public UIKeyNavigation() { }

	public GameObject Get(Vector3 专丟一丂三东丂丕三, float 丛丟丆丅丆丞丟丗丁 = 1, float 世下业丈东丟万丝丂 = 1) { }

	public static UIKeyNavigation get_current() { }

	public bool get_isColliderEnabled() { }

	public GameObject GetDown() { }

	public GameObject GetLeft() { }

	public GameObject GetRight() { }

	public GameObject GetUp() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void OnKey(KeyCode 丁丑上丌下专丈一丆) { }

	public override void OnNavigate(KeyCode 丁丑上丌下专丈一丆) { }

	private void Start() { }

	private static bool 丁不七且丞世一三与(GameObject 丂丄丝丂业一丝丆丟) { }

	protected static Vector3 上丝且一丈丑丗丂上(GameObject 丂丄丝丂业一丝丆丟) { }

}
