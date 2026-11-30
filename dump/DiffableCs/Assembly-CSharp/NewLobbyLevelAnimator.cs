//Type is in global namespace

public class NewLobbyLevelAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 世丟丛丕丕丗丒丂下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丟丛丕丕丗丒丂下(int <>1__state) { }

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

	internal enum 业丑丏东万三丁上丆 : int
	{
		None = 0,
		PromoOffers = 1,
		Premium = 2,
	}

	private const int 业与且且专三丝且丅; //Field offset: 0x0
	public float buttonAlphaTime; //Field offset: 0x20
	public float timeBetweenShineAndTip; //Field offset: 0x24
	public float timeTipShown; //Field offset: 0x28
	public List<GameObject> buttons; //Field offset: 0x30
	public List<GameObject> tips; //Field offset: 0x38
	public List<GameObject> shines; //Field offset: 0x40
	public List<业丑丏东万三丁上丆> conditions; //Field offset: 0x48
	private bool 不丘丘丅丛丛丌世专; //Field offset: 0x50

	public NewLobbyLevelAnimator() { }

	private void Awake() { }

	public void OnMouseDown() { }

	[IteratorStateMachine(typeof(世丟丛丕丕丗丒丂下))]
	private IEnumerator Start() { }

}
