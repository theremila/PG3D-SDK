namespace PGCompany;

internal sealed class TimerUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丌丒不下丐世不下丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TimerUI <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForSeconds>5__2; //Field offset: 0x28
		private int <minTime>5__3; //Field offset: 0x30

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
		public 丌丒不下丐世不下丗(int <>1__state) { }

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

	[SerializeField]
	private 上七丌世丄丆丁丏世 _format; //Field offset: 0x50
	[SerializeField]
	private UILabel _timerLabel; //Field offset: 0x58
	[SerializeField]
	internal string prefixString; //Field offset: 0x60
	[SerializeField]
	private string localizationKey; //Field offset: 0x68
	[SerializeField]
	private string formatString; //Field offset: 0x70
	[SerializeField]
	private bool _showZero; //Field offset: 0x78
	[SerializeField]
	private Color alternativeColor; //Field offset: 0x7C
	private Coroutine 与万丟丏丏一世丞丅; //Field offset: 0x90
	private 丁丕三丟业丟七专不 一丈三世上丙丄丝丙; //Field offset: 0x98
	private Action 万丙七丕丒丘业丛三; //Field offset: 0xA0
	private Action 丆一丄三丁丛丗东且; //Field offset: 0xA8
	private float 丙丝丝丟三丅丁丂丗; //Field offset: 0xB0
	private Func<Int32, String> 上一下业与丛专丁丗; //Field offset: 0xB8
	internal Nullable<Int32> 一丂业东丛丒丗东一; //Field offset: 0xC0
	private Nullable<Color> 丕一丏丄与丈丝丈丁; //Field offset: 0xC8

	private Color 丂丅丂丐上丄世且丕
	{
		private get { } //Length: 208
	}

	public TimerUI() { }

	private void Awake() { }

	private void OnApplicationFocus(bool 丐丆丅丕丛世丏丆上) { }

	private void OnApplicationPause(bool 业丕丝丙丗万专丕一) { }

	private void OnEnable() { }

	private void 一丈专丂上丛且下丁() { }

	internal void 丁业丘不万丘丁东与() { }

	[IteratorStateMachine(typeof(丌丒不下丐世不下丗))]
	private IEnumerator 丆丒不丕丞丁丒七丞() { }

	private void 万不丝东丈丘七丙丐(Func<Int32, String> 丝下丝上丌丅丕世丒) { }

	private Color 上与七丕丛专与丗万() { }

	private void 下七专丕丝下丝丌世() { }

	internal void 不丈业丌专上上世丅() { }

	[CompilerGenerated]
	private string 丑丈万丆丑丘上专丙(int 丘三丘万丐与丐丂丗) { }

	private void 丑三丂丄且三丕丆丆(int 丘三丘万丐与丐丂丗) { }

	internal void 丘丒丑专万不与丞世(string 丞丝丒万丄上丒丅丑) { }

	internal void 丙一丈丞上万丑业丝(int 丘三丘万丐与丐丂丗, Action 丒丝丛下上世世丞丛 = null, float 与丟东丛三丆丑丗丆 = 0, Func<Int32, String> 丝下丝上丌丅丕世丒 = null, Action 丟与丝丏且与丗丘丐 = null) { }

	[CompilerGenerated]
	private string 丛丒世且下七世东万(int 丘三丘万丐与丐丂丗) { }

	internal void 东丆业万丅与专不丕(string 三上上丒东丘丝一丅) { }

	internal void 丟专不上一丈且丙三() { }

}
