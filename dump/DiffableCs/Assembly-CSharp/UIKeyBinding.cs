//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	internal enum 丂下下一不丏东丐丒 : int
	{
		Any = 0,
		Shift = 1,
		Control = 2,
		Alt = 3,
		None = 4,
	}

	internal enum 丅丟业丌三不丕丒不 : int
	{
		PressAndClick = 0,
		Select = 1,
		All = 2,
	}

	private static List<UIKeyBinding> 业丕丄丈丐上三丏丆; //Field offset: 0x0
	public KeyCode keyCode; //Field offset: 0x20
	public 丂下下一不丏东丐丒 modifier; //Field offset: 0x24
	public 丅丟业丌三不丕丒不 action; //Field offset: 0x28
	private bool 丘丗丈世万三丟下三; //Field offset: 0x2C
	private bool 上世且丘丒且三上丝; //Field offset: 0x2D
	private bool 专世丘丘丅丙下丌且; //Field offset: 0x2E

	private static UIKeyBinding() { }

	public UIKeyBinding() { }

	public static bool IsBound(KeyCode 丁丑上丌下专丈一丆) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnSubmit() { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 一东丐专七丂业丄丒() { }

	protected override bool 下丒三丗丅丙丈丒三() { }

	protected override void 业东丛丙三丆丘丏丕(bool 上丝上丏丟丑万丘丂) { }

}
