namespace Rilisoft;

public class ToggleGroupHalper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIToggle, Boolean> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丏丗三丟东丌业丗专(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 七丛专业丗丝一三且
	{
		public string name; //Field offset: 0x10

		public 七丛专业丗丝一三且() { }

		internal bool 丐丏下丗丑丅丄丁丄(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丆下丛业丐业东丑丐
	{
		public string name; //Field offset: 0x10
		public ToggleGroupHalper <>4__this; //Field offset: 0x18

		public 丆下丛业丐业东丑丐() { }

		internal void 丈丝丂丟下丂一丄专() { }

	}

	[CompilerGenerated]
	private sealed class 万上丑丄且一且三丘
	{
		public string goName; //Field offset: 0x10

		public 万上丑丄且一且三丘() { }

		internal bool 七东丐丝丁东丁丛丛(UIToggle t) { }

	}

	[SerializeField]
	private int _toggleGroup; //Field offset: 0x20
	private Dictionary<UIToggle, EventDelegate> 世一三东不三世丈丑; //Field offset: 0x28
	[CompilerGenerated]
	private Action<String, Boolean> 丌丆七丗丁丙不且丂; //Field offset: 0x30

	public event Action<String, Boolean> 丌丆七丗丁丙不且丂
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ToggleGroupHalper() { }

	[CompilerGenerated]
	public void add_OnSelectedToggleChanged(Action<String, Boolean> 丞丟丟上七丗不下丐) { }

	public UIToggle GetSelectedToggle() { }

	public List<UIToggle> GetToggles() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnSelectedToggleChanged(Action<String, Boolean> 丞丟丟上七丗不下丐) { }

	public void SelectToggle(string 上与且丟丕丙丐丈上) { }

	private void 三业丅三丕三不丞与(string 丐下丄丆丏世丁一一) { }

	[CompilerGenerated]
	private bool 丗丐丒丆与丕丛丌与(UIToggle 丑世万丝与上七丗丗) { }

}
