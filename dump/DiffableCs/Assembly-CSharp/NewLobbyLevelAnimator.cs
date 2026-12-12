//Type is in global namespace

public class NewLobbyLevelAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上世东与一三三万一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NewLobbyLevelAnimator <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private UISprite <sprite>5__3; //Field offset: 0x30
		private float <startTm>5__4; //Field offset: 0x38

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
		public 上世东与一三三万一(int <>1__state) { }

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

	internal enum 丕丌丏业丟业丘丗丄 : int
	{
		None = 0,
		PromoOffers = 1,
		Premium = 2,
	}

	private const int 东丘下丛丆丟与下一; //Field offset: 0x0
	public float buttonAlphaTime; //Field offset: 0x20
	public float timeBetweenShineAndTip; //Field offset: 0x24
	public float timeTipShown; //Field offset: 0x28
	public List<GameObject> buttons; //Field offset: 0x30
	public List<GameObject> tips; //Field offset: 0x38
	public List<GameObject> shines; //Field offset: 0x40
	public List<丕丌丏业丟业丘丗丄> conditions; //Field offset: 0x48
	private bool 丐丝三专且不丛且三; //Field offset: 0x50

	public NewLobbyLevelAnimator() { }

	private void Awake() { }

	public void OnMouseDown() { }

	[IteratorStateMachine(typeof(上世东与一三三万一))]
	private IEnumerator Start() { }

}
