namespace Xsolla.Core.Browser;

internal class Keyboard2DBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__11_0(KeyCode key) { }

	}

	private static readonly List<KeyCode> SystemKeys; //Field offset: 0x0
	private static readonly Dictionary<KeyCode, String> ModificationKeys; //Field offset: 0x8
	private static readonly Dictionary<KeyCode, String> NumpadKeys; //Field offset: 0x10
	private static readonly List<KeyCode> AllKeyCodes; //Field offset: 0x18
	private IXsollaBrowserKeyboardInput keyboardInput; //Field offset: 0x20
	[CompilerGenerated]
	private Action EscapePressed; //Field offset: 0x28

	public event Action EscapePressed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private static Keyboard2DBehaviour() { }

	public Keyboard2DBehaviour() { }

	[CompilerGenerated]
	private void <Update>b__9_0(KeyCode code) { }

	[CompilerGenerated]
	public void add_EscapePressed(Action value) { }

	private void Awake() { }

	[CompilerGenerated]
	public void remove_EscapePressed(Action value) { }

	private void Update() { }

}
