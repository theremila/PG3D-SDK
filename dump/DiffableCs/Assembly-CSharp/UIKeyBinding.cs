//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	internal enum 丁且丏上东丝专上丗 : int
	{
		PressAndClick = 0,
		Select = 1,
		All = 2,
	}

	internal enum 丟丌丑丛丆丌不丏丝 : int
	{
		Any = 0,
		Shift = 1,
		Control = 2,
		Alt = 3,
		None = 4,
	}

	private static List<UIKeyBinding> 丑丑万丈丑万丏丒万; //Field offset: 0x0
	public KeyCode keyCode; //Field offset: 0x20
	public 丟丌丑丛丆丌不丏丝 modifier; //Field offset: 0x24
	public 丁且丏上东丝专上丗 action; //Field offset: 0x28
	private bool 三丞丛东与万丈与丄; //Field offset: 0x2C
	private bool 三丟世丗丘丙丝万业; //Field offset: 0x2D
	private bool 丟丘丐丏丌丂与丌不; //Field offset: 0x2E

	private static UIKeyBinding() { }

	public UIKeyBinding() { }

	public static bool IsBound(KeyCode 丞丝丒万丄上丒丅丑) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnSubmit() { }

	protected override void Start() { }

	protected override void Update() { }

	protected override bool 丒世专丅丅丙丅丈业() { }

	protected override void 且丕且丒丝且丌丂上(bool 丏不七丁丑丞东丁下) { }

	protected override void 世不且与丅丅东不丅() { }

}
