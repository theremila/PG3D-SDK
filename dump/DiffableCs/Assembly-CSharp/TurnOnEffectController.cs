//Type is in global namespace

public class TurnOnEffectController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丐丈丗丆丘三丑不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurnOnEffectController <>4__this; //Field offset: 0x20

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
		public 丕丐丈丗丆丘三丑不(int <>1__state) { }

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
	private List<GameObject> effect; //Field offset: 0x20
	[SerializeField]
	private float timeRemainingInSeconds; //Field offset: 0x28
	[Header("TuerOff by Click")]
	[SerializeField]
	private bool turnOffByClick; //Field offset: 0x2C
	[Header("TuerOff by timer")]
	[SerializeField]
	private bool turnOffByTime; //Field offset: 0x2D

	public TurnOnEffectController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丕丐丈丗丆丘三丑不))]
	private IEnumerator 丁丞业丕丒丈与丌丛() { }

	private void 世丝七丝专上丕世丏() { }

}
