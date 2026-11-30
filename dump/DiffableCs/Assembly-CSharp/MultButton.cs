//Type is in global namespace

public class MultButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__21_0; //Field offset: 0x8
		public static Func<GameObject, Boolean> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 不万丆七丒丂丄上一(GameObject x) { }

		internal bool 丒专丈一丈丝丕丅一(GameObject x) { }

	}

	private enum 丞丕世且丂丄丙且丅 : int
	{
		normal = 0,
		pressed = 1,
		disabled = 2,
	}

	[SerializeField]
	private GameObject[] _objects; //Field offset: 0x20
	private 丞丕世且丂丄丙且丅 丗丁丈丒丕三丗东丅; //Field offset: 0x28
	[Header("Colors")]
	[Header("normal")]
	public Color normal; //Field offset: 0x2C
	[Header("pressed")]
	public Color pressed; //Field offset: 0x3C
	[Header("disabled")]
	public Color disabled; //Field offset: 0x4C
	[SerializeField]
	private string _normalSpriteName; //Field offset: 0x60
	[SerializeField]
	private string _pressedSpriteName; //Field offset: 0x68
	[SerializeField]
	private string _disabledSpriteName; //Field offset: 0x70

	public string 上丏丁丘丄丟丛上丏
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string 丏世丞丟与世世丕丂
	{
		 get { } //Length: 5
		 set { } //Length: 73
	}

	public string 且不丈丏丟丛丆不丅
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public MultButton() { }

	public void AddTargetObject(GameObject 上且不丌万丒丛一丆) { }

	public string get_disabledSpriteName() { }

	public string get_normalSpriteName() { }

	public string get_pressedSpriteName() { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	public void set_disabledSpriteName(string 丞丟丟上七丗不下丐) { }

	public void set_normalSpriteName(string 丞丟丟上七丗不下丐) { }

	public void set_pressedSpriteName(string 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void 丑丁七丙丙上丏丒丐(丞丕世且丂丄丙且丅 丗丁丈丒丕三丗东丅) { }

	private void 丗三丙丄专丝三丒丝(string 不丟丅上丒丄丛丐丆) { }

	private void 业丆丗丒三丌七万丏(Color 一东上上丐与丘丐东) { }

}
