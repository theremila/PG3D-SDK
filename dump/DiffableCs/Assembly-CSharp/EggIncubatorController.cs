//Type is in global namespace

public class EggIncubatorController : MonoBehaviour
{
	internal enum 上专丘一一业丅万丑 : int
	{
		empty = 0,
		needTimeStart = 1,
		needTimePause = 2,
		ready = 3,
		noConnectionToServer = 4,
	}

	[CompilerGenerated]
	private sealed class 丐丟与不丙七且丛业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丐丟与不丙七且丛业(int <>1__state) { }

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

	protected const string 丐丙丘上业下丙丏万; //Field offset: 0x0
	[SerializeField]
	private GameObject eggTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject readyParticles; //Field offset: 0x28
	[SerializeField]
	private GameObject startParticles; //Field offset: 0x30
	[SerializeField]
	private GameObject emptyTexture; //Field offset: 0x38
	[SerializeField]
	private GameObject startTexture; //Field offset: 0x40
	[SerializeField]
	private GameObject startTexture2; //Field offset: 0x48
	[SerializeField]
	private GameObject pauseTexture; //Field offset: 0x50
	[SerializeField]
	private GameObject pauseTexture2; //Field offset: 0x58
	[SerializeField]
	private UILabel labelTimer; //Field offset: 0x60
	[SerializeField]
	private UISprite panelColor; //Field offset: 0x68
	[SerializeField]
	private UIToggle selectedToggle; //Field offset: 0x70
	[SerializeField]
	private GameObject createEffect; //Field offset: 0x78
	[SerializeField]
	private GameObject connectingWaiting; //Field offset: 0x80
	[SerializeField]
	private AudioClip eggSound; //Field offset: 0x88
	private 上专丘一一业丅万丑 丟丛丁丄一丗东七丁; //Field offset: 0x90
	private 上专丘一一业丅万丑 丑丑七丕丗丆丅丑丙; //Field offset: 0x94
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x98

	public UIBasicSprite 丒且丏丑七丂丒丗丐
	{
		 get { } //Length: 119
	}

	public EggIncubatorController() { }

	public void ActiveStartParticles() { }

	public UIBasicSprite get_Icon() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	public void OnIncubatorClick() { }

	public void ShowCreate() { }

	public void UpdateState(上专丘一一业丅万丑 丒丕三丗七且丑丄且) { }

	public void UpdateState() { }

	[IteratorStateMachine(typeof(丐丟与不丙七且丛业))]
	private IEnumerator 丘丈丟丒世业下丏丙() { }

}
