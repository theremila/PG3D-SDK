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

		internal bool 与丐丆丐三东七丁丐(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丄上世丙一丝丟丗东
	{
		public string goName; //Field offset: 0x10

		public 丄上世丙一丝丟丗东() { }

		internal bool 丙丙东万丈东丟丐与(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丆世丂丒东丙丙上丄
	{
		public string name; //Field offset: 0x10

		public 丆世丂丒东丙丙上丄() { }

		internal bool 丆丞丄且丕丛丘丗丑(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丞丟且丑与丂丐丈丅
	{
		public string name; //Field offset: 0x10
		public ToggleGroupHalper <>4__this; //Field offset: 0x18

		public 丞丟且丑与丂丐丈丅() { }

		internal void 上丗丒丌丟丐丝丁丁() { }

	}

	[SerializeField]
	private int _toggleGroup; //Field offset: 0x20
	private Dictionary<UIToggle, EventDelegate> 上丝与一丂专丒丌丌; //Field offset: 0x28
	[CompilerGenerated]
	private Action<String, Boolean> 七丙丄下世丘上丕丁; //Field offset: 0x30

	public event Action<String, Boolean> 七丙丄下世丘上丕丁
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ToggleGroupHalper() { }

	[CompilerGenerated]
	public void add_OnSelectedToggleChanged(Action<String, Boolean> 丞丟丙丅下万丒丙七) { }

	public UIToggle GetSelectedToggle() { }

	public List<UIToggle> GetToggles() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnSelectedToggleChanged(Action<String, Boolean> 丞丟丙丅下万丒丙七) { }

	public void SelectToggle(string 业业丝下丄丌丂丆东) { }

	[CompilerGenerated]
	private bool 丆丒七丗万万三万丙(UIToggle 丝丟丟下七丟三且丞) { }

	private void 丞丘世丆万丄三丂丅(string 丞七专万丞丐一三丒) { }

}
