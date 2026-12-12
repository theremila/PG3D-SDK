//Type is in global namespace

[RequireComponent(typeof(UIInput))]
public class UIInputFocusAtEnable : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙丁丐丙三丟丁丛东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIInputFocusAtEnable <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__2; //Field offset: 0x28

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
		public 丙丁丐丙三丟丁丛东(int <>1__state) { }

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

	private const float 丗不东丝丈丁丅下不; //Field offset: 0x0
	private bool 丄三丙丆且丐丌丅一; //Field offset: 0x20
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private UIInput _input; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Применить только один раз")]
	private bool _onlyOnce; //Field offset: 0x30

	public UIInputFocusAtEnable() { }

	private void Awake() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丙丁丐丙三丟丁丛东))]
	private IEnumerator 且丞丅上丂一丞上丑() { }

}
