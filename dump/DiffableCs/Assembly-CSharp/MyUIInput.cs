//Type is in global namespace

public class MyUIInput : UIInput
{
	[CompilerGenerated]
	private sealed class 丆下且丈丛丌与丐丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MyUIInput <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆下且丈丛丌与丐丂(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丗与东丑丟丐三丏丂 : int
	{
		None = 0,
		Reselect = 1,
		ReopenKeyboard = 2,
	}

	public float heightKeyboard; //Field offset: 0x130
	public Action onKeyboardInter; //Field offset: 0x138
	public Action onKeyboardCancel; //Field offset: 0x140
	public Action onKeyboardVisible; //Field offset: 0x148
	public Action onKeyboardHide; //Field offset: 0x150
	private bool 三与丈丁不三丑丈不; //Field offset: 0x158
	private UIInputOnGUI 丘丗七丛上丅丆不且; //Field offset: 0x160
	private bool 丒万一丂业七世丈丌; //Field offset: 0x168

	public MyUIInput() { }

	private void Awake() { }

	public void DeselectInput() { }

	public float GetKeyboardHeight() { }

	private void OnApplicationPause(bool 丐与丄丏丑不丐业与) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	protected virtual void OnSelect(bool 丅丌丌丈万业丆且七) { }

	private void Update() { }

	[IteratorStateMachine(typeof(丆下且丈丛丌与丐丂))]
	private IEnumerator 七三东七丅世丌上丒() { }

	private void 丅上丝专丘不丛上丌() { }

	internal static bool 丅业丈世丆世丐丞丝(UIInput 丂丑丄专丁丌丟丝上, UIInput 丌丌丒丂业丗丑上丛) { }

	internal static 丗与东丑丟丐三丏丂 丈丒丐与丕丞业上丅(bool 上丝上丏丟丑万丘丂, bool 不与东丌与丅丅业一, bool 丏三丌丗丘七丗丒丘, bool 万不丑丝丗丞不一不, bool 丄下七丐丆不丄丑万) { }

	private void 丏一丂丟丈丅丛不一() { }

	private void 丕丐丕丄上丅丐三丈(DeviceOrientation 丝七丕且丆丗丂丆丗) { }

	protected void 丞丌东且丄丕七丁下() { }

}
