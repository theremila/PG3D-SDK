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

		internal bool 丕下丙丐丛一丌丏丈(GameObject x) { }

		internal bool 丞丐丂下丒丄专丌丆(GameObject x) { }

	}

	private enum 丙丒丅丒丄丙丏丒丛 : int
	{
		normal = 0,
		pressed = 1,
		disabled = 2,
	}

	[SerializeField]
	private GameObject[] _objects; //Field offset: 0x20
	private 丙丒丅丒丄丙丏丒丛 丒丕三丗七且丑丄且; //Field offset: 0x28
	[Header("normal")]
	[Header("Colors")]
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

	public string 丁与丙东丅三丟丕丟
	{
		 get { } //Length: 5
		 set { } //Length: 73
	}

	public string 世业丆世丏丏丝七丌
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string 丞丌丘三丙丒一丏丙
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public MultButton() { }

	public void AddTargetObject(GameObject 丂丄丝丂业一丝丆丟) { }

	public string get_disabledSpriteName() { }

	public string get_normalSpriteName() { }

	public string get_pressedSpriteName() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	public void set_disabledSpriteName(string 丞丟丙丅下万丒丙七) { }

	public void set_normalSpriteName(string 丞丟丙丅下万丒丙七) { }

	public void set_pressedSpriteName(string 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void 丏丆丒丘三丑丙不丑(丙丒丅丒丄丙丏丒丛 丒丕三丗七且丑丄且) { }

	private void 丒上丂丑不三丗东丁(string 丕东丟专且丁丒丁丑) { }

	private void 业下丆丈下专丟丞丑(Color 丌丝丅丈丛丑下丕丐) { }

}
